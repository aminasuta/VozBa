import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';


export class ListStationsRequest extends BasePagedQuery {
  search?: string | null;
}


export interface ListStationsQueryDto {
  id: number;
  name: string;
  city: string;
  latitude: number;
  longitude: number;
}

export type ListStationsResponse = PageResult<ListStationsQueryDto>;
