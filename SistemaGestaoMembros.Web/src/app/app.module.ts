import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';

// Interceptors
import { AuthInterceptor } from './core/interceptors/auth.interceptor';

// Components - Auth
import { LoginComponent } from './features/auth/login/login.component';
import { RegisterComponent } from './features/auth/register/register.component';

// Components - Dashboard
import { DashboardComponent } from './features/dashboard/dashboard.component';

// Components - Membros
import { MembrosListComponent } from './features/membros/list/membros-list.component';
import { MembroFormComponent } from './features/membros/form/membro-form.component';

// Components - Audit
import { AuditComponent } from './features/audit/audit.component';

// Components - Mensalidades
import { MensalidadesListComponent } from './features/mensalidades/list/mensalidades-list.component';
import { PagarMensalidadeComponent } from './features/mensalidades/pagar/pagar-mensalidade.component';
import { CriarMensalidadeComponent } from './features/mensalidades/criar/criar-mensalidade.component';

// Components - Planos
import { PlanosListComponent } from './features/planos/list/planos-list.component';
import { PlanoFormComponent } from './features/planos/form/plano-form.component';

// Components - Shared
import { NavbarComponent } from './shared/components/navbar/navbar.component';

@NgModule({
  declarations: [
    AppComponent,
    LoginComponent,
    RegisterComponent,
    DashboardComponent,
    MembrosListComponent,
    MembroFormComponent,
    AuditComponent,
    MensalidadesListComponent,
    PagarMensalidadeComponent,
    CriarMensalidadeComponent,
    PlanosListComponent,
    PlanoFormComponent,
    NavbarComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    FormsModule,
    ReactiveFormsModule
  ],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: AuthInterceptor,
      multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
