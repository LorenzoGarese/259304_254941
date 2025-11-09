export enum PATHS {
  PRODUCTS = 'Product',
}

export enum SEGMENTS{
  NEW = 'new',
}

const idParam = ':id'

export const PRODUCT_LIST_URL = 'menu';

export const PRODUCT_FORM_URL = `${PATHS.PRODUCTS}/${idParam}`;

export const getProductFormUrl = (id: string | number): string => {
  let url = PRODUCT_FORM_URL;
  return url.replace(idParam, id?.toString());
};

export const ADD_PRODUCT_URL = getProductFormUrl(SEGMENTS.NEW);