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
  return NextResponse.json(await prisma.expense.findMany({ orderBy: { date: "desc" }, take: 200 }));
}

export async function POST(req: Request) {
  const me = await who();
  if (!me || !(await hasPerm(me.role, "expenses.view"))) {
    return NextResponse.json({ error: "المصروفات تحتاج صلاحية" }, { status: 403 });
  }
  const b = await req.json();
  if (!b.title || b.amount === undefined) return NextResponse.json({ error: "البيان والمبلغ مطلوبان" }, { status: 400 });
  const e = await prisma.expense.create({
    data: { branchId: me?.branchId || (await prisma.branch.findFirst())?.id, title: String(b.title), amount: Number(b.amount), note: String(b.note || "") },
  });
  await audit("CREATE", "Expense", e.id, `مصروف ${e.title}: ${e.amount}`, me?.name, me?.id);
  return NextResponse.json(e);
}

export async function DELETE(req: Request) {
  const me = await who();
  if (!me || !(await hasPerm(me.role, "expenses.view"))) {
    return NextResponse.json({ error: "المصروفات تحتاج صلاحية" }, { status: 403 });
  }
  const { searchParams } = new URL(req.url);
  const id = searchParams.get("id");
  if (!id) return NextResponse.json({ error: "مطلوب" }, { status: 400 });
  await prisma.expense.delete({ where: { id } });
  await audit("DELETE", "Expense", id, "حذف مصروف", me?.name, me?.id);
  return NextResponse.json({ ok: true });
}
