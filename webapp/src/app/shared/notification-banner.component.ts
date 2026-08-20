import { Component, inject } from '@angular/core';
import { NotificationService } from './notification.service';

@Component({
  selector: 'app-notification-banner',
  standalone: true,
  template: `
    @if (notificationService.current(); as notification) {
      <div class="banner" [class.banner--error]="notification.type === 'error'"
           [class.banner--success]="notification.type === 'success'">
        <span>{{ notification.message }}</span>
        <button type="button" (click)="notificationService.clear()" aria-label="Cerrar">×</button>
      </div>
    }
  `,
  styles: [
    `
      .banner {
        position: fixed;
        top: 1rem;
        left: 50%;
        transform: translateX(-50%);
        z-index: 1000;
        display: flex;
        align-items: center;
        gap: 1rem;
        padding: 0.75rem 1.25rem;
        border-radius: 6px;
        box-shadow: 0 2px 8px rgba(0, 0, 0, 0.2);
        font-size: 0.95rem;
      }
      .banner--error {
        background: #fdecea;
        color: #611a15;
        border: 1px solid #f5c6cb;
      }
      .banner--success {
        background: #eafaf1;
        color: #14532d;
        border: 1px solid #b7ebc6;
      }
      .banner button {
        background: none;
        border: none;
        font-size: 1.1rem;
        cursor: pointer;
        line-height: 1;
        color: inherit;
      }
    `,
  ],
})
export class NotificationBannerComponent {
  protected readonly notificationService = inject(NotificationService);
}
