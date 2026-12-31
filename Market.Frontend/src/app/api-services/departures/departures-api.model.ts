import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';


export class ListDeparturesRequest extends BasePagedQuery {
  fromStationId?: number | null;
  toStationId?: number | null;

  departureFromUtc?: string | null;

  departureToUtc?: string | null;
}


export interface ListDeparturesQueryDto {
  id: number;
  trainNumber: string;
  fromStationName: string;
  toStationName: string;
  departureAtUtc: string;
  arrivalAtUtc: string;
  price: number;
}

export type ListDeparturesResponse = PageResult<ListDeparturesQueryDto>;

export interface GetDepartureByIdQueryDto {
  id: number;
  trainId: number;
  fromStationId: number;
  toStationId: number;
  departureAtUtc: string;
  arrivalAtUtc: string;
  price: number;
}


export interface UpsertDepartureCommand {
  trainId: number;
  fromStationId: number;
  toStationId: number;
  departureAtUtc: string;
  arrivalAtUtc: string;
  price: number;
}
