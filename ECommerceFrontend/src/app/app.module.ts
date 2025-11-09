import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LoginFormComponent } from './components/login-form/login-form.component';
import { UserService } from './services/user-service';
import { RegisterUserComponent } from './components/register-user/register-user.component';
import { MainmenuComponent } from './components/mainmenu/mainmenu.component';
import { ProductListComponent } from './components/product-list/product-list.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms'; 
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { AdministrationModule } from './components/administration-module/administration-module.component';
import { BackButtonComponent } from './components/back-button/back-button.component';
import { UserCartComponent } from './components/user-cart/user-cart.component';
import { PurchaseInterfaceComponent } from './components/purchase-interface/purchase-interface.component';
import { UserItemComponent } from './components/user-item/user-item.component';
import { LoaderComponent } from './components/loader/loader.component';
import { ItemProductComponent } from './components/item-product/item-product.component';
import { ProductFilterPipe } from './components/product-list/pipes/product-filter.pipe';
import { PurchaseHistoryComponent } from './components/purchase-history/purchase-history.component';
import { LoadingInterceptor } from './interceptors/loading.interceptor';
import { ProductDetailsComponent } from './components/product-details/product-details.component';
import { PromotionListComponent } from './components/promotion-list/promotion-list.component';
import { PromotionItemComponent } from './components/promotion-item/promotion-item.component';
import { ClientEditComponent } from './components/client-edit/client-edit.component';
import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
import { ResponseInterceptor } from './interceptors/response.interceptor';


@NgModule({
  declarations: [
    AppComponent,
    LoginFormComponent,
    RegisterUserComponent,
    MainmenuComponent,
    ProductListComponent,
    BackButtonComponent,
    UserCartComponent,
    PurchaseInterfaceComponent,
    UserItemComponent,
    LoaderComponent,
    ItemProductComponent,
    ProductFilterPipe,
    PurchaseHistoryComponent,
    ProductDetailsComponent,
    PromotionListComponent,
    PromotionItemComponent,
    ClientEditComponent,
    AdministrationModule
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    FormsModule, 
    ReactiveFormsModule, 
    MatSnackBarModule,
  ],
  providers: [
    UserService, 
    {
      provide: HTTP_INTERCEPTORS,
      useClass: LoadingInterceptor,
      multi: true,
    },
    {
      provide: HTTP_INTERCEPTORS,
      useClass: ResponseInterceptor,
      multi: true,
    },
  ],
  bootstrap: [AppComponent],
})
export class AppModule { }
