import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { NotificationBannerComponent } from './shared/notification-banner.component';

@Component({
  imports: [RouterOutlet, RouterLink, RouterLinkActive, NotificationBannerComponent],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {}
