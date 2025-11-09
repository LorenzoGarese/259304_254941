import { Pipe, PipeTransform } from '@angular/core';
import { Product } from 'src/app/models/product';

@Pipe({
  name: 'productFilter'
})
export class ProductFilterPipe implements PipeTransform {

  transform(products: Product[] | undefined, filterValue: string): Product[] {
    if(!products) {
      return [];
    }
    return products.filter((product) => product.name.toLowerCase().includes(filterValue.toLowerCase())
                                      || product.brand.name.toLowerCase().includes(filterValue.toLowerCase())
                                        || product.category.name.toLowerCase().includes(filterValue.toLowerCase()));
  }

}
