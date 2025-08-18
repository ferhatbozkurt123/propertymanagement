import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { ReactiveFormsModule } from '@angular/forms';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { AuthInterceptor } from './interceptors/auth.interceptor';

// Components (only non-standalone ones)
import { NavbarComponent } from './components/navbar/navbar.component';
import { PropertyModalComponent } from './components/property-modal/property-modal.component';
import { ConfirmModalComponent } from './components/confirm-modal/confirm-modal.component';
import { ImageUploadModalComponent } from './components/image-upload-modal/image-upload-modal.component';

@NgModule({
  declarations: [
    AppComponent,
    NavbarComponent,
    PropertyModalComponent,
    ConfirmModalComponent,
    ImageUploadModalComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    ReactiveFormsModule,
    NgbModule
  ],
  providers: [
    { provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
