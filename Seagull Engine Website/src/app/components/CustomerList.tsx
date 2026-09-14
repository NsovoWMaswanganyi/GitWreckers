import { useState } from "react";
import { Card } from "./ui/card";
import { Input } from "./ui/input";
import { Badge } from "./ui/badge";
import { Search, User, Ship, Mail, Phone } from "lucide-react";

interface Customer {
  id: string;
  name: string;
  email: string;
  phone: string;
  vesselName: string;
  vesselModel: string;
  status: "active" | "inactive";
  lastService: string;
}

interface CustomerListProps {
  onSelectCustomer: (customer: Customer) => void;
}

export function CustomerList({ onSelectCustomer }: CustomerListProps) {
  const [searchTerm, setSearchTerm] = useState("");

  const customers: Customer[] = [
    {
      id: "1",
      name: "Captain James Morgan",
      email: "j.morgan@email.com",
      phone: "+27 82 123 4567",
      vesselName: "Sea Voyager",
      vesselModel: "Bayliner 45 Cruiser",
      status: "active",
      lastService: "2026-04-15"
    },
    {
      id: "2",
      name: "Sarah Thompson",
      email: "s.thompson@email.com",
      phone: "+27 83 234 5678",
      vesselName: "Ocean's Eleven",
      vesselModel: "Sunseeker 68 Sport",
      status: "active",
      lastService: "2026-04-10"
    },
    {
      id: "3",
      name: "Michael van der Berg",
      email: "mvdberg@email.com",
      phone: "+27 84 345 6789",
      vesselName: "Blue Horizon",
      vesselModel: "Azimut 50 Flybridge",
      status: "active",
      lastService: "2026-03-28"
    },
    {
      id: "4",
      name: "Linda Petersen",
      email: "linda.p@email.com",
      phone: "+27 81 456 7890",
      vesselName: "Wave Runner",
      vesselModel: "Princess 42",
      status: "inactive",
      lastService: "2026-02-14"
    },
    {
      id: "5",
      name: "David Nkosi",
      email: "d.nkosi@email.com",
      phone: "+27 82 567 8901",
      vesselName: "African Spirit",
      vesselModel: "Fairline Squadron 58",
      status: "active",
      lastService: "2026-04-20"
    },
    {
      id: "6",
      name: "Emma Botha",
      email: "emma.botha@email.com",
      phone: "+27 83 678 9012",
      vesselName: "Serenity",
      vesselModel: "Jeanneau 54",
      status: "active",
      lastService: "2026-04-18"
    },
    {
      id: "7",
      name: "Robert Williams",
      email: "r.williams@email.com",
      phone: "+27 84 789 0123",
      vesselName: "Marlin Express",
      vesselModel: "Sea Ray 510 Sundancer",
      status: "active",
      lastService: "2026-04-05"
    },
    {
      id: "8",
      name: "Thandiwe Zulu",
      email: "t.zulu@email.com",
      phone: "+27 81 890 1234",
      vesselName: "Coastal Dream",
      vesselModel: "Bavaria 46 Cruiser",
      status: "inactive",
      lastService: "2026-01-22"
    },
    {
      id: "9",
      name: "Johan Pretorius",
      email: "johan.p@email.com",
      phone: "+27 82 901 2345",
      vesselName: "Cape Explorer",
      vesselModel: "Lagoon 450 Catamaran",
      status: "active",
      lastService: "2026-04-12"
    },
    {
      id: "10",
      name: "Patricia O'Connor",
      email: "patricia.oc@email.com",
      phone: "+27 83 012 3456",
      vesselName: "Irish Mist",
      vesselModel: "Hatteras 60 Motor Yacht",
      status: "active",
      lastService: "2026-04-22"
    }
  ];

  const filteredCustomers = customers.filter(customer =>
    customer.name.toLowerCase().includes(searchTerm.toLowerCase()) ||
    customer.vesselName.toLowerCase().includes(searchTerm.toLowerCase()) ||
    customer.email.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return (
    <Card className="p-4">
      <div className="mb-4">
        <h2 className="text-xl mb-3 flex items-center gap-2" style={{ color: '#1F3042' }}>
          <User className="w-5 h-5" />
          Customer Directory
        </h2>

        <div className="relative">
          <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 w-4 h-4" style={{ color: '#5881A6' }} />
          <Input
            type="text"
            placeholder="Search by name, vessel, or email..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            className="pl-10"
            style={{
              backgroundColor: '#ffffff',
              borderColor: '#8B6F47',
              color: '#000000'
            }}
          />
        </div>
      </div>

      <div className="space-y-2 max-h-[600px] overflow-y-auto">
        {filteredCustomers.length === 0 ? (
          <div className="text-center py-8" style={{ color: '#5881A6' }}>
            <User className="w-12 h-12 mx-auto mb-2 opacity-50" />
            <p>No customers found</p>
          </div>
        ) : (
          filteredCustomers.map((customer) => (
            <div
              key={customer.id}
              onClick={() => onSelectCustomer(customer)}
              className="p-3 border rounded-lg cursor-pointer hover:shadow-md transition-shadow"
              style={{ borderColor: '#D4C4B0' }}
            >
              <div className="flex items-start justify-between mb-2">
                <div className="flex-1">
                  <div className="flex items-center gap-2 mb-1">
                    <p style={{ color: '#1F3042' }}>{customer.name}</p>
                    <Badge
                      className="text-xs"
                      style={{
                        backgroundColor: customer.status === 'active' ? '#06B6D4' : '#6B7280',
                        color: '#ffffff'
                      }}
                    >
                      {customer.status}
                    </Badge>
                  </div>

                  <div className="flex items-center gap-1 text-xs mb-1" style={{ color: '#5881A6' }}>
                    <Ship className="w-3 h-3" />
                    <span>{customer.vesselName} - {customer.vesselModel}</span>
                  </div>

                  <div className="grid grid-cols-2 gap-2 text-xs" style={{ color: '#5881A6' }}>
                    <div className="flex items-center gap-1">
                      <Mail className="w-3 h-3" />
                      <span>{customer.email}</span>
                    </div>
                    <div className="flex items-center gap-1">
                      <Phone className="w-3 h-3" />
                      <span>{customer.phone}</span>
                    </div>
                  </div>
                </div>
              </div>

              <div className="text-xs pt-2 border-t" style={{ borderColor: '#D4C4B0', color: '#5881A6' }}>
                Last Service: {customer.lastService}
              </div>
            </div>
          ))
        )}
      </div>

      <div className="mt-3 pt-3 border-t text-xs text-center" style={{ color: '#5881A6' }}>
        Showing {filteredCustomers.length} of {customers.length} customers
      </div>
    </Card>
  );
}
