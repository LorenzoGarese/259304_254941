import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginFormComponent } from './components/login-form/login-form.component';
import { RegisterUserComponent } from './components/register-user/register-user.component';
import { MainmenuComponent } from './components/mainmenu/mainmenu.component';
import { PRODUCT_LIST_URL } from './utils/routes';
import { ProductListComponent } from './components/product-list/product-list.component';
import { UserCartComponent } from './components/user-cart/user-cart.component';
import { PurchaseInterfaceComponent } from './components/purchase-interface/purchase-interface.component';
import { AuthGuard } from './guards/auth.guard';
import { PurchaseHistoryComponent} from './components/purchase-history/purchase-history.component';
import { ProductDetailsComponent} from './components/product-details/product-details.component';
import { PromotionListComponent } from './components/promotion-list/promotion-list.component';
import { ClientEditComponent } from './components/client-edit/client-edit.component';
import { AdministrationModule } from './components/administration-module/administration-module.component';

const routes: Routes = [
  { path: 'home', component: MainmenuComponent},
  { path: 'login', component: LoginFormComponent },
  { path: 'register', component: RegisterUserComponent },
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: 'user', component: ClientEditComponent, canActivate: [AuthGuard]},
  { path: 'administration-module', component: AdministrationModule, canActivate: [AuthGuard]},
  { path: PRODUCT_LIST_URL, component: ProductListComponent },
  { path: 'user-cart', component: UserCartComponent },
  { path: 'purchase-interface', component: PurchaseInterfaceComponent },
  { path: 'purchase-history', component: PurchaseHistoryComponent },
  { path: 'product/:id', component: ProductDetailsComponent },
  { path: 'promotion-list', component: PromotionListComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
