import { NextResponse } from "next/server";
import { prisma } from "@/lib/db";
import { currentUser } from "@/lib/auth";
import { audit } from "@/lib/audit";
import { hasPerm } from "@/lib/permissions";

async function who() {
  return currentUser();
}

export async function GET() {
  const me = await who();
  if (!me) return NextResponse.json({ error: "غير مصرح" }, { status: 401 });
  return NextResponse.json(await prisma.supplier.findMany({ orderBy: { name: "asc" } }));
}

export async function POST(req: Request) {
  const me = await who();
  if (!me || !(await hasPerm(me.role, "purchases.manage"))) {
    return NextResponse.json({ error: "المشتريات تحتاج صلاحية" }, { status: 403 });
  }
  const b = await req.json();
  if (!b.name) return NextResponse.json({ error: "الاسم مطلوب" }, { status: 400 });
  const s = await prisma.supplier.create({
    data: { name: String(b.name), phone: String(b.phone || ""), address: String(b.address || "") },
  });
  await audit("CREATE", "Supplier", s.id, `إضافة مورد ${s.name}`, me?.name, me?.id);
  return NextResponse.json(s);
}
