import { Card } from "./ui/card";
import { Badge } from "./ui/badge";
import { Bell, AlertTriangle, Info, XCircle } from "lucide-react";

interface Alert {
  id: string;
  engineId: string;
  engineName: string;
  type: "critical" | "warning" | "info";
  message: string;
  timestamp: string;
}

interface AlertsPanelProps {
  alerts: Alert[];
}

export function AlertsPanel({ alerts }: AlertsPanelProps) {
  const getAlertIcon = (type: string) => {
    switch (type) {
      case "critical":
        return <XCircle className="w-5 h-5 text-red-500" />;
      case "warning":
        return <AlertTriangle className="w-5 h-5 text-yellow-500" />;
      case "info":
        return <Info className="w-5 h-5 text-blue-500" />;
      default:
        return null;
    }
  };

  const getAlertBadge = (type: string) => {
    switch (type) {
      case "critical":
        return <Badge className="bg-red-500 text-white">Critical</Badge>;
      case "warning":
        return <Badge className="bg-yellow-500 text-white">Warning</Badge>;
      case "info":
        return <Badge className="bg-blue-500 text-white">Info</Badge>;
      default:
        return null;
    }
  };

  return (
    <Card className="p-6">
      <div className="flex items-center justify-between mb-6">
        <h2 className="text-2xl flex items-center gap-2">
          <Bell className="w-6 h-6" />
          Active Alerts
        </h2>
        <Badge variant="outline">{alerts.length} alerts</Badge>
      </div>

      <div className="space-y-3">
        {alerts.length === 0 ? (
          <div className="text-center py-8 text-gray-500">
            <Bell className="w-12 h-12 mx-auto mb-2 opacity-50" />
            <p>No active alerts</p>
          </div>
        ) : (
          alerts.map((alert) => (
            <div
              key={alert.id}
              className="flex items-start gap-4 p-4 border rounded-lg"
            >
              {getAlertIcon(alert.type)}
              <div className="flex-1">
                <div className="flex items-center gap-2 mb-1">
                  <span>{alert.engineName}</span>
                  {getAlertBadge(alert.type)}
                </div>
                <p className="text-sm mb-1">{alert.message}</p>
                <p className="text-xs text-gray-500">{alert.timestamp}</p>
              </div>
            </div>
          ))
        )}
      </div>
    </Card>
  );
}
