import { Card } from "./ui/card";
import { Badge } from "./ui/badge";
import { Ship, Calendar, Wrench, FileText } from "lucide-react";

interface CustomerDashboardProps {
  customerName: string;
  customerId: string;
}

export function CustomerDashboard({ customerName, customerId }: CustomerDashboardProps) {
  const customerData = {
    "1": {
      vesselName: "Sea Voyager",
      vesselModel: "Bayliner 45 Cruiser",
      lastService: "April 15, 2026",
      nextService: "July 15, 2026",
      engineHours: 1247,
      recentInvoices: [
        { id: "INV-2026-0415", date: "April 15, 2026", amount: 15420.00, status: "paid" },
        { id: "INV-2026-0115", date: "January 15, 2026", amount: 8750.00, status: "paid" }
      ]
    },
    "2": {
      vesselName: "Ocean's Eleven",
      vesselModel: "Sunseeker 68 Sport",
      lastService: "April 10, 2026",
      nextService: "July 10, 2026",
      engineHours: 892,
      recentInvoices: [
        { id: "INV-2026-0410", date: "April 10, 2026", amount: 22500.00, status: "paid" }
      ]
    },
    "3": {
      vesselName: "Blue Horizon",
      vesselModel: "Azimut 50 Flybridge",
      lastService: "March 28, 2026",
      nextService: "June 28, 2026",
      engineHours: 1653,
      recentInvoices: [
        { id: "INV-2026-0328", date: "March 28, 2026", amount: 18900.00, status: "pending" }
      ]
    }
  };

  const data = customerData[customerId as keyof typeof customerData] || customerData["1"];

  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl mb-2" style={{ color: '#1F3042' }}>
          Welcome, {customerName}!
        </h2>
        <p style={{ color: '#5881A6' }}>Manage your vessel and service history</p>
      </div>

      {/* Vessel Info */}
      <Card className="p-6">
        <h3 className="text-xl mb-4 flex items-center gap-2" style={{ color: '#1F3042' }}>
          <Ship className="w-5 h-5" />
          Your Vessel
        </h3>
        <div className="grid grid-cols-2 gap-4">
          <div>
            <p className="text-sm mb-1" style={{ color: '#5881A6' }}>Vessel Name</p>
            <p style={{ color: '#1F3042' }}>{data.vesselName}</p>
          </div>
          <div>
            <p className="text-sm mb-1" style={{ color: '#5881A6' }}>Model</p>
            <p style={{ color: '#1F3042' }}>{data.vesselModel}</p>
          </div>
          <div>
            <p className="text-sm mb-1" style={{ color: '#5881A6' }}>Engine Hours</p>
            <p style={{ color: '#1F3042' }}>{data.engineHours.toLocaleString()}h</p>
          </div>
          <div>
            <p className="text-sm mb-1" style={{ color: '#5881A6' }}>Status</p>
            <Badge className="text-white" style={{ backgroundColor: '#06B6D4' }}>Active</Badge>
          </div>
        </div>
      </Card>

      {/* Service Schedule */}
      <Card className="p-6">
        <h3 className="text-xl mb-4 flex items-center gap-2" style={{ color: '#1F3042' }}>
          <Calendar className="w-5 h-5" />
          Service Schedule
        </h3>
        <div className="space-y-3">
          <div className="flex justify-between items-center p-3 rounded" style={{ backgroundColor: '#F0F4F8' }}>
            <div>
              <p style={{ color: '#1F3042' }}>Last Service</p>
              <p className="text-sm" style={{ color: '#5881A6' }}>{data.lastService}</p>
            </div>
            <Badge className="text-white" style={{ backgroundColor: '#10B981' }}>Completed</Badge>
          </div>
          <div className="flex justify-between items-center p-3 rounded" style={{ backgroundColor: '#F0F4F8' }}>
            <div>
              <p style={{ color: '#1F3042' }}>Next Scheduled Service</p>
              <p className="text-sm" style={{ color: '#5881A6' }}>{data.nextService}</p>
            </div>
            <Badge className="text-white" style={{ backgroundColor: '#5881A6' }}>Upcoming</Badge>
          </div>
        </div>
      </Card>

      {/* Recent Invoices */}
      <Card className="p-6">
        <h3 className="text-xl mb-4 flex items-center gap-2" style={{ color: '#1F3042' }}>
          <FileText className="w-5 h-5" />
          Recent Invoices
        </h3>
        <div className="space-y-2">
          {data.recentInvoices.map((invoice) => (
            <div
              key={invoice.id}
              className="flex justify-between items-center p-3 border rounded"
              style={{ borderColor: '#D4C4B0' }}
            >
              <div>
                <p style={{ color: '#1F3042' }}>{invoice.id}</p>
                <p className="text-sm" style={{ color: '#5881A6' }}>{invoice.date}</p>
              </div>
              <div className="text-right">
                <p style={{ color: '#1F3042' }}>R{invoice.amount.toFixed(2)}</p>
                <Badge
                  className="text-white text-xs"
                  style={{
                    backgroundColor: invoice.status === 'paid' ? '#10B981' : '#EAB308'
                  }}
                >
                  {invoice.status}
                </Badge>
              </div>
            </div>
          ))}
        </div>
      </Card>
    </div>
  );
}
