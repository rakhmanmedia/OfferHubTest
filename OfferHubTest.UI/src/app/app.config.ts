import { ApplicationConfig } from '@angular/core';
import { provideRouter } from '@angular/router';

import { routes } from './app.routes';
import { provideHttpClient } from '@angular/common/http';
import { OFFERHUB_API_URL } from './core/tokens/app-injection-tokens';
import { environment } from './environments/environment';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    provideHttpClient(),
    { provide: OFFERHUB_API_URL, useValue: environment.offerHubApiUrl }
  ]
};
