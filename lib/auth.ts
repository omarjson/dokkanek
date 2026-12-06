import { createHash, createHmac, randomBytes, timingSafeEqual } from "crypto";
import { cookies } from "next/headers";
import { prisma } from "./db";

export const SESSION_COOKIE = "dk_session";
export const SESSION_TTL = 60 * 60 * 12; // 12 ساعة

export function hashPassword(password: string): string {
  return createHash("sha256").update(`dokkanek:${password}`).digest("hex");
}

// سر توقيع الجلسات: AUTH_SECRET من البيئة إن وجد، وإلا يُولَّد مرة واحدة ويُحفظ في الإعدادات
async function sessionSecret(): Promise<string> {
  if (process.env.AUTH_SECRET) return process.env.AUTH_SECRET;
  const row = await prisma.setting.findUnique({ where: { key: "session_secret" } });
  if (row?.value) return row.value;
  const value = randomBytes(32).toString("hex");
  try {
    await prisma.setting.create({ data: { key: "session_secret", value } });
    return value;
  } catch {
    // سباق بين طلبين: أول من كتب يفوز
    const again = await prisma.setting.findUnique({ where: { key: "session_secret" } });
    return again?.value || value;
  }
}

function sign(payload: string, secret: string): string {
  return createHmac("sha256", secret).update(payload).digest("hex");
}

// قيمة الكوكي: <userId>.<exp>.<hmac> — التوقيع يمنع انتحال هوية أي مستخدم بتعديل الكوكي
export async function signSession(userId: string): Promise<string> {
  const exp = Math.floor(Date.now() / 1000) + SESSION_TTL;
  const payload = `${userId}.${exp}`;
  return `${payload}.${sign(payload, await sessionSecret())}`;
}

export function sessionCookieOptions() {
  return {
    httpOnly: true,
    path: "/",
    maxAge: SESSION_TTL,
    sameSite: "lax" as const,
    secure: process.env.NODE_ENV === "production",
  };
}

// يعيد معرّف المستخدم فقط إذا كان التوقيع صحيحا ولم تنته المدة
export async function readSessionId(): Promise<string | null> {
  const raw = cookies().get(SESSION_COOKIE)?.value || "";
  const parts = raw.split(".");
  if (parts.length !== 3) return null;
  const [id, exp, sig] = parts;
  if (!id || !/^\d+$/.test(exp)) return null;
  if (Number(exp) * 1000 < Date.now()) return null;
  const expected = sign(`${id}.${exp}`, await sessionSecret());
  const given = Buffer.from(sig, "utf8");
  const want = Buffer.from(expected, "utf8");
  if (given.length !== want.length || !timingSafeEqual(given, want)) return null;
  return id;
}

export async function currentUser() {
  const id = await readSessionId();
  if (!id) return null;
  const user = await prisma.user.findUnique({ where: { id }, include: { branch: true } });
  if (!user || !user.active) return null;
  return user;
}

export async function requireRoles(roles: string[]) {
  const user = await currentUser();
  if (!user || !roles.includes(user.role)) return null;
  return user;
}
