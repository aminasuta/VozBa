import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';


export class ListWagonsRequest extends BasePagedQuery {
  trainId!: number;

  class?: number | null;
}

export interface ListWagonsQueryDto {
  id: number;
  number: number;
  class: number;
  seatCount: number;
}

export type ListWagonsResponse = PageResult<ListWagonsQueryDto>;


export interface GetWagonByIdQueryDto {
  id: number;
  trainId: number;
  number: number;
  class: number;
  seatCount: number;
}


export interface CreateWagonCommand {
  trainId: number;
  number: number;
  class: number;
  seatCount: number;
}


export interface UpdateWagonCommand {
  number: number;
  class: number;
  seatCount: number;
}
