import { NextResponse } from "next/server";
import { prisma } from "@/lib/db";
import { currentUser } from "@/lib/auth";
import { audit } from "@/lib/audit";

async function who() {
  return currentUser();
}

export async function GET() {
  const me = await who();
  if (!me) return NextResponse.json({ error: "غير مصرح" }, { status: 401 });
  return NextResponse.json(await prisma.customer.findMany({ orderBy: { name: "asc" } }));
}

export async function POST(req: Request) {
  const me = await who();
  const b = await req.json();
  if (!b.name) return NextResponse.json({ error: "الاسم مطلوب" }, { status: 400 });
  const c = await prisma.customer.create({
    data: {
      name: String(b.name),
      phone: String(b.phone || ""),
      address: String(b.address || ""),
      creditLimit: Number(b.creditLimit || 0),
    },
  });
  await audit("CREATE", "Customer", c.id, `إضافة زبون ${c.name}`, me?.name, me?.id);
  return NextResponse.json(c);
}
