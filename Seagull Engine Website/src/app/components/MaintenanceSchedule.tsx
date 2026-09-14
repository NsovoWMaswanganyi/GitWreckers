import { Card } from "./ui/card";
import { Badge } from "./ui/badge";
import { Button } from "./ui/button";
import { Calendar, Wrench, AlertCircle, CheckCircle2 } from "lucide-react";

interface MaintenanceItem {
  id: string;
  engineId: string;
  engineName: string;
  task: string;
  dueDate: string;
  status: "overdue" | "due-soon" | "scheduled" | "completed";
  hoursRemaining: number;
}

interface MaintenanceScheduleProps {
  items: MaintenanceItem[];
  onComplete: (id: string) => void;
}

export function MaintenanceSchedule({ items, onComplete }: MaintenanceScheduleProps) {
  const getStatusBadge = (status: string) => {
    switch (status) {
      case "overdue":
        return <Badge className="bg-red-500 text-white">Overdue</Badge>;
      case "due-soon":
        return <Badge className="bg-yellow-500 text-white">Due Soon</Badge>;
      case "scheduled":
        return <Badge className="bg-blue-500 text-white">Scheduled</Badge>;
      case "completed":
        return <Badge className="bg-green-500 text-white">Completed</Badge>;
      default:
        return null;
    }
  };

  const getStatusIcon = (status: string) => {
    switch (status) {
      case "overdue":
      case "due-soon":
        return <AlertCircle className="w-5 h-5 text-yellow-500" />;
      case "completed":
        return <CheckCircle2 className="w-5 h-5 text-green-500" />;
      default:
        return <Wrench className="w-5 h-5 text-blue-500" />;
    }
  };

  const sortedItems = [...items].sort((a, b) => {
    const statusOrder = { overdue: 0, "due-soon": 1, scheduled: 2, completed: 3 };
    return statusOrder[a.status] - statusOrder[b.status];
  });

  return (
    <Card className="p-6">
      <div className="flex items-center justify-between mb-6">
        <h2 className="text-2xl flex items-center gap-2">
          <Calendar className="w-6 h-6" />
          Maintenance Schedule
        </h2>
      </div>

      <div className="space-y-3">
        {sortedItems.map((item) => (
          <div
            key={item.id}
            className="flex items-center justify-between p-4 border rounded-lg hover:bg-gray-50 transition-colors"
          >
            <div className="flex items-center gap-4 flex-1">
              {getStatusIcon(item.status)}
              <div className="flex-1">
                <div className="flex items-center gap-2 mb-1">
                  <span>{item.task}</span>
                  {getStatusBadge(item.status)}
                </div>
                <div className="text-sm text-gray-600">
                  {item.engineName} • Due: {item.dueDate} • {item.hoursRemaining}h remaining
                </div>
              </div>
            </div>

            {item.status !== "completed" && (
              <Button
                onClick={() => onComplete(item.id)}
                variant="outline"
                size="sm"
              >
                Mark Complete
              </Button>
            )}
          </div>
        ))}
      </div>
    </Card>
  );
}
