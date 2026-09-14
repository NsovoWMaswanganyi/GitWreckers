import { Card } from "./ui/card";
import { Badge } from "./ui/badge";
import { Activity, AlertTriangle, CheckCircle, Gauge, Droplets, Thermometer } from "lucide-react";

interface EngineData {
  id: string;
  name: string;
  status: "running" | "idle" | "warning" | "offline";
  rpm: number;
  temperature: number;
  oilPressure: number;
  fuelLevel: number;
  hours: number;
}

interface EngineOverviewProps {
  engines: EngineData[];
  onEngineSelect: (id: string) => void;
}

export function EngineOverview({ engines, onEngineSelect }: EngineOverviewProps) {
  const getStatusColor = (status: string) => {
    switch (status) {
      case "running": return "bg-green-500";
      case "idle": return "bg-blue-500";
      case "warning": return "bg-yellow-500";
      case "offline": return "bg-gray-500";
      default: return "bg-gray-500";
    }
  };

  const getStatusIcon = (status: string) => {
    switch (status) {
      case "running": return <Activity className="w-4 h-4" />;
      case "warning": return <AlertTriangle className="w-4 h-4" />;
      case "idle": return <CheckCircle className="w-4 h-4" />;
      default: return null;
    }
  };

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
      {engines.map((engine) => (
        <Card
          key={engine.id}
          className="p-6 cursor-pointer hover:shadow-lg transition-shadow"
          onClick={() => onEngineSelect(engine.id)}
        >
          <div className="flex items-center justify-between mb-4">
            <h3 className="text-xl">{engine.name}</h3>
            <Badge className={`${getStatusColor(engine.status)} text-white flex items-center gap-1`}>
              {getStatusIcon(engine.status)}
              {engine.status}
            </Badge>
          </div>

          <div className="space-y-3">
            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2 text-gray-600">
                <Gauge className="w-4 h-4" />
                <span className="text-sm">RPM</span>
              </div>
              <span>{engine.rpm.toLocaleString()}</span>
            </div>

            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2 text-gray-600">
                <Thermometer className="w-4 h-4" />
                <span className="text-sm">Temperature</span>
              </div>
              <span>{engine.temperature}°F</span>
            </div>

            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2 text-gray-600">
                <Droplets className="w-4 h-4" />
                <span className="text-sm">Oil Pressure</span>
              </div>
              <span>{engine.oilPressure} PSI</span>
            </div>

            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2 text-gray-600">
                <Activity className="w-4 h-4" />
                <span className="text-sm">Engine Hours</span>
              </div>
              <span>{engine.hours.toLocaleString()}h</span>
            </div>

            <div className="mt-4 pt-4 border-t">
              <div className="flex items-center justify-between text-sm">
                <span className="text-gray-600">Fuel Level</span>
                <span>{engine.fuelLevel}%</span>
              </div>
              <div className="w-full bg-gray-200 rounded-full h-2 mt-2">
                <div
                  className={`h-2 rounded-full ${engine.fuelLevel < 20 ? 'bg-red-500' : 'bg-blue-500'}`}
                  style={{ width: `${engine.fuelLevel}%` }}
                />
              </div>
            </div>
          </div>
        </Card>
      ))}
    </div>
  );
}
