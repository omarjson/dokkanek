import { NextResponse } from "next/server";
import type { NextRequest } from "next/server";

const MUTATING = new Set(["POST", "PUT", "PATCH", "DELETE"]);

// مسارات تعتمد على مفتاح x-api-key وليس على كوكي الجلسة: لا تنطبق عليها حماية CSRF
function keyAuthed(pathname: string) {
  return pathname.startsWith("/api/v1/") || pathname.startsWith("/api/mcp");
}

// الحماية من CSRF: أي طلب يغيّر بيانات ويأتي من أصل آخر يُرفض قبل أن يصل للمسار.
// المتصفحات ترسل Origin مع POST/PUT/PATCH/DELETE؛ نرفض ما لا يطابق مضيف الطلب،
// ونتحقق من Referer كخطة بديلة. العملاء غير المتصفحات (بدون Origin) يمرون كما كانوا.
function crossOriginReject(req: NextRequest): NextResponse | null {
  if (!MUTATING.has(req.method)) return null;
  if (keyAuthed(req.nextUrl.pathname)) return null;

  const reject = () =>
    NextResponse.json({ error: "طلب من أصل غير موثوق" }, { status: 403 });

  if (req.headers.get("sec-fetch-site") === "cross-site") return reject();

  const host = req.headers.get("x-forwarded-host") || req.headers.get("host");
  const origin = req.headers.get("origin");
  if (origin === "null") return reject();
  if (origin) {
    try {
      if (!host || new URL(origin).host !== host) return reject();
    } catch {
      return reject();
    }
    return null;
  }

  const referer = req.headers.get("referer");
  if (referer) {
    try {
      if (!host || new URL(referer).host !== host) return reject();
    } catch {
      return reject();
    }
  }
  return null;
}

export function middleware(req: NextRequest) {
  const { pathname } = req.nextUrl;
  const rejected = crossOriginReject(req);
  if (rejected) return rejected;

  if (
    pathname.startsWith("/login") ||
    pathname.startsWith("/setup") ||
    pathname.startsWith("/track") ||
    pathname.startsWith("/offline") ||
    pathname === "/sw.js" ||
    pathname === "/manifest.webmanifest" ||
    pathname === "/icon" ||
    pathname === "/icon.svg" ||
    pathname.startsWith("/api/auth") ||
    pathname.startsWith("/api/setup") ||
    pathname.startsWith("/api/track") ||
    pathname.startsWith("/api/v1/docs") ||
    pathname.startsWith("/api/v1/products") ||
    pathname.startsWith("/api/v1/sales") ||
    pathname.startsWith("/api/mcp") ||
    pathname.startsWith("/_next") ||
    pathname === "/favicon.ico"
  ) {
    return NextResponse.next();
  }
  if (!req.cookies.get("dk_session")) {
    const url = req.nextUrl.clone();
    url.pathname = "/login";
    return NextResponse.redirect(url);
  }
  return NextResponse.next();
}

export const config = {
  matcher: ["/((?!_next/static|_next/image|favicon.ico).*)"],
};
