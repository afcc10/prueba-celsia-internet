import { Injectable, signal } from '@angular/core';

export type NotificationType = 'error' | 'success';

export interface Notification {
  type: NotificationType;
  message: string;
}

@Injectable({ providedIn: 'root' })
export class NotificationService {
  readonly current = signal<Notification | null>(null);
  private timeoutId?: ReturnType<typeof setTimeout>;

  showError(message: string): void {
    this.show({ type: 'error', message });
  }

  showSuccess(message: string): void {
    this.show({ type: 'success', message });
  }

  clear(): void {
    this.current.set(null);
  }

  private show(notification: Notification): void {
    clearTimeout(this.timeoutId);
    this.current.set(notification);
    this.timeoutId = setTimeout(() => this.clear(), 5000);
  }
}
