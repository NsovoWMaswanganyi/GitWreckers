import { Card } from "./ui/card";
import { Badge } from "./ui/badge";
import { Button } from "./ui/button";
import { Separator } from "./ui/separator";
import { FileText, Printer, Download, Calendar, User, Ship } from "lucide-react";

interface ServiceItem {
  id: string;
  category: "Maintenance" | "Repair" | "Parts" | "Labor" | "Inspection" | "Emergency";
  service: string;
  description: string;
  quantity: number;
  unitPrice: number;
  total: number;
}

interface InvoiceData {
  invoiceNumber: string;
  date: string;
  dueDate: string;
  customerName: string;
  vesselName: string;
  vesselModel: string;
  services: ServiceItem[];
  subtotal: number;
  tax: number;
  total: number;
  status: "paid" | "pending" | "overdue";
}

interface InvoiceProps {
  invoice: InvoiceData;
}

export function Invoice({ invoice }: InvoiceProps) {
  const getCategoryColor = (category: string) => {
    switch (category) {
      case "Maintenance": return "#5881A6";
      case "Repair": return "#DC2626";
      case "Parts": return "#8B6F47";
      case "Labor": return "#06B6D4";
      case "Inspection": return "#10B981";
      case "Emergency": return "#EAB308";
      default: return "#5881A6";
    }
  };

  const getStatusBadge = (status: string) => {
    switch (status) {
      case "paid":
        return <Badge className="text-white" style={{ backgroundColor: '#10B981' }}>Paid</Badge>;
      case "pending":
        return <Badge className="text-white" style={{ backgroundColor: '#EAB308' }}>Pending</Badge>;
      case "overdue":
        return <Badge className="text-white" style={{ backgroundColor: '#DC2626' }}>Overdue</Badge>;
      default:
        return null;
    }
  };

  const groupedServices = invoice.services.reduce((acc, service) => {
    if (!acc[service.category]) {
      acc[service.category] = [];
    }
    acc[service.category].push(service);
    return acc;
  }, {} as Record<string, ServiceItem[]>);

  return (
    <Card className="max-w-4xl mx-auto p-4">
      {/* Header */}
      <div className="flex items-start justify-between mb-4">
        <div>
          <div className="flex items-center gap-2 mb-1">
            <Ship className="w-6 h-6" style={{ color: '#1F3042' }} />
            <h1 className="text-2xl" style={{ color: '#1F3042' }}>Seagull Engine</h1>
          </div>
          <p className="text-xs" style={{ color: '#5881A6' }}>Marine Engine Services • 1234 Harbor Drive, Marina Bay • (555) 123-4567</p>
        </div>
        <div className="text-right">
          <div className="flex items-center gap-2 justify-end mb-1">
            <FileText className="w-5 h-5" style={{ color: '#1F3042' }} />
            <h2 className="text-xl" style={{ color: '#1F3042' }}>INVOICE</h2>
          </div>
          <p className="text-sm" style={{ color: '#1F3042' }}>#{invoice.invoiceNumber}</p>
          {getStatusBadge(invoice.status)}
        </div>
      </div>

      <Separator className="my-3" />

      {/* Customer & Vessel Info */}
      <div className="grid grid-cols-2 gap-6 mb-4">
        <div>
          <h3 className="mb-1 flex items-center gap-1 text-sm" style={{ color: '#1F3042' }}>
            <User className="w-3 h-3" />
            Bill To
          </h3>
          <p className="text-sm" style={{ color: '#1F3042' }}>{invoice.customerName}</p>
          <p className="text-xs" style={{ color: '#5881A6' }}>
            Vessel: {invoice.vesselName} • {invoice.vesselModel}
          </p>
        </div>
        <div>
          <h3 className="mb-1 flex items-center gap-1 text-sm" style={{ color: '#1F3042' }}>
            <Calendar className="w-3 h-3" />
            Invoice Details
          </h3>
          <div className="space-y-0.5 text-xs">
            <div className="flex justify-between">
              <span style={{ color: '#5881A6' }}>Invoice Date:</span>
              <span style={{ color: '#1F3042' }}>{invoice.date}</span>
            </div>
            <div className="flex justify-between">
              <span style={{ color: '#5881A6' }}>Due Date:</span>
              <span style={{ color: '#1F3042' }}>{invoice.dueDate}</span>
            </div>
          </div>
        </div>
      </div>

      <Separator className="my-3" />

      {/* Services by Category */}
      <div className="mb-4">
        <h3 className="mb-2 text-sm" style={{ color: '#1F3042' }}>Services Performed</h3>

        {Object.entries(groupedServices).map(([category, items]) => (
          <div key={category} className="mb-3">
            <div className="flex items-center gap-2 mb-1.5 p-1 rounded" style={{ backgroundColor: '#F0F4F8' }}>
              <Badge
                className="text-white text-xs"
                style={{ backgroundColor: getCategoryColor(category) }}
              >
                {category}
              </Badge>
            </div>

            <div className="space-y-1.5">
              {items.map((item) => (
                <div key={item.id} className="pl-2 border-l-2" style={{ borderColor: getCategoryColor(category) }}>
                  <div className="flex justify-between items-start">
                    <div className="flex-1">
                      <p className="text-sm" style={{ color: '#1F3042' }}>{item.service}</p>
                      <p className="text-xs" style={{ color: '#5881A6' }}>
                        {item.description}
                      </p>
                    </div>
                    <div className="text-right ml-4 min-w-[120px]">
                      <p className="text-xs" style={{ color: '#5881A6' }}>
                        {item.quantity} × R{item.unitPrice.toFixed(2)}
                      </p>
                      <p className="text-sm" style={{ color: '#1F3042' }}>
                        R{item.total.toFixed(2)}
                      </p>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>
        ))}
      </div>

      <Separator className="my-3" />

      {/* Totals */}
      <div className="flex justify-end mb-3">
        <div className="w-56 space-y-1">
          <div className="flex justify-between text-xs">
            <span style={{ color: '#5881A6' }}>Subtotal:</span>
            <span style={{ color: '#1F3042' }}>R{invoice.subtotal.toFixed(2)}</span>
          </div>
          <div className="flex justify-between text-xs">
            <span style={{ color: '#5881A6' }}>Tax (15%):</span>
            <span style={{ color: '#1F3042' }}>R{invoice.tax.toFixed(2)}</span>
          </div>
          <Separator />
          <div className="flex justify-between">
            <span style={{ color: '#1F3042' }}>Total:</span>
            <span style={{ color: '#1F3042' }}>R{invoice.total.toFixed(2)}</span>
          </div>
        </div>
      </div>

      {/* Actions */}
      <div className="flex gap-2 justify-end pt-3 border-t">
        <Button
          variant="outline"
          size="sm"
          className="flex items-center gap-1"
          style={{ borderColor: '#8B6F47', color: '#1F3042' }}
        >
          <Printer className="w-3 h-3" />
          Print
        </Button>
        <Button
          variant="outline"
          size="sm"
          className="flex items-center gap-1"
          style={{ borderColor: '#8B6F47', color: '#1F3042' }}
        >
          <Download className="w-3 h-3" />
          Download
        </Button>
        <Button
          size="sm"
          className="text-white"
          style={{ backgroundColor: '#8B6F47' }}
        >
          Send Invoice
        </Button>
      </div>

      {/* Footer Notes */}
      <div className="mt-3 pt-3 border-t text-center text-xs" style={{ color: '#5881A6' }}>
        <p>Thank you for your business! Payment due within 30 days. Questions? billing@seagullengine.com</p>
      </div>
    </Card>
  );
}
