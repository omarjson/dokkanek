import { NextResponse } from "next/server";
import { prisma } from "@/lib/db";
import { currentUser } from "@/lib/auth";
import { createSale } from "@/lib/sales";

export async function GET() {
  const me = await currentUser();
  if (!me) return NextResponse.json({ error: "غير مصرح" }, { status: 401 });
  const sales = await prisma.sale.findMany({
    orderBy: { date: "desc" },
    take: 100,
    include: { customer: true, cashier: true, items: true },
  });
  return NextResponse.json(sales);
}

export async function POST(req: Request) {
  const me = await currentUser();
  const b = await req.json();
  try {
    const r = await createSale(b, me);
    return NextResponse.json({ ok: true, id: r.id, no: r.no });
  } catch (e) {
    return NextResponse.json({ error: String((e as Error)?.message || e) }, { status: 400 });
  }
}
