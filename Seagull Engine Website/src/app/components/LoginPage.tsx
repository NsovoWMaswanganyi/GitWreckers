import { useState } from "react";
import { Card } from "./ui/card";
import { Input } from "./ui/input";
import { Button } from "./ui/button";
import { Label } from "./ui/label";
import { Anchor, LogIn, User } from "lucide-react";

interface LoginPageProps {
  onLogin: (user: { email: string; role: "customer" | "owner"; name: string; id: string }) => void;
}

export function LoginPage({ onLogin }: LoginPageProps) {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");

  const demoUsers = [
    {
      id: "owner-1",
      email: "owner@seagullengine.com",
      password: "owner123",
      role: "owner" as const,
      name: "Admin User"
    },
    {
      id: "1",
      email: "james@email.com",
      password: "customer123",
      role: "customer" as const,
      name: "Captain James Morgan"
    },
    {
      id: "2",
      email: "sarah@email.com",
      password: "customer123",
      role: "customer" as const,
      name: "Sarah Thompson"
    },
    {
      id: "3",
      email: "michael@email.com",
      password: "customer123",
      role: "customer" as const,
      name: "Michael van der Berg"
    }
  ];

  const handleLogin = (e: React.FormEvent) => {
    e.preventDefault();
    setError("");

    const user = demoUsers.find(
      u => u.email === email && u.password === password
    );

    if (user) {
      onLogin({
        email: user.email,
        role: user.role,
        name: user.name,
        id: user.id
      });
    } else {
      setError("Invalid email or password");
    }
  };

  const fillDemoCredentials = (userType: "owner" | "customer") => {
    if (userType === "owner") {
      setEmail("owner@seagullengine.com");
      setPassword("owner123");
    } else {
      setEmail("james@email.com");
      setPassword("customer123");
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center" style={{ backgroundColor: '#F0F4F8' }}>
      <Card className="w-full max-w-md p-8">
        <div className="text-center mb-8">
          <div className="flex items-center justify-center gap-2 mb-2">
            <Anchor className="w-10 h-10" style={{ color: '#1F3042' }} />
            <h1 className="text-3xl" style={{ color: '#1F3042' }}>Seagull Engine</h1>
          </div>
          <p style={{ color: '#5881A6' }}>Marine Engine Management System</p>
        </div>

        <form onSubmit={handleLogin} className="space-y-4">
          <div>
            <Label htmlFor="email" style={{ color: '#1F3042' }}>Email</Label>
            <Input
              id="email"
              type="email"
              placeholder="Enter your email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
              style={{
                backgroundColor: '#ffffff',
                borderColor: '#8B6F47',
                color: '#000000'
              }}
            />
          </div>

          <div>
            <Label htmlFor="password" style={{ color: '#1F3042' }}>Password</Label>
            <Input
              id="password"
              type="password"
              placeholder="Enter your password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
              style={{
                backgroundColor: '#ffffff',
                borderColor: '#8B6F47',
                color: '#000000'
              }}
            />
          </div>

          {error && (
            <div className="text-sm text-center" style={{ color: '#DC2626' }}>
              {error}
            </div>
          )}

          <Button
            type="submit"
            className="w-full text-white flex items-center justify-center gap-2"
            style={{ backgroundColor: '#8B6F47' }}
          >
            <LogIn className="w-4 h-4" />
            Sign In
          </Button>
        </form>

        <div className="mt-6 pt-6 border-t">
          <p className="text-sm text-center mb-3" style={{ color: '#5881A6' }}>
            Demo Accounts:
          </p>
          <div className="flex gap-2">
            <Button
              type="button"
              variant="outline"
              size="sm"
              className="flex-1"
              onClick={() => fillDemoCredentials("owner")}
              style={{ borderColor: '#8B6F47', color: '#1F3042' }}
            >
              Owner Login
            </Button>
            <Button
              type="button"
              variant="outline"
              size="sm"
              className="flex-1"
              onClick={() => fillDemoCredentials("customer")}
              style={{ borderColor: '#8B6F47', color: '#1F3042' }}
            >
              Customer Login
            </Button>
          </div>
        </div>

        <div className="mt-4 text-xs text-center" style={{ color: '#5881A6' }}>
          <p>Owner: owner@seagullengine.com / owner123</p>
          <p>Customer: james@email.com / customer123</p>
        </div>
      </Card>
    </div>
  );
}
