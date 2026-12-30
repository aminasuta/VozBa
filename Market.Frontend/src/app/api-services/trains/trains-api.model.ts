import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

/**
 * Query parameters for GET /Trains
 * Corresponds to: ListTrainsQuery.cs
 */
export class ListTrainsRequest extends BasePagedQuery {
  search?: string | null;
}

/**
 * Response item for GET /Trains
 * Corresponds to: ListTrainsQueryDto.cs
 */
export interface ListTrainsQueryDto {
  id: number;
  number: string;
  name: string;
  wagonCount: number;
  seatCount: number;
}

export type ListTrainsResponse = PageResult<ListTrainsQueryDto>;

/**
 * Response for GET /Trains/{id}
 * Corresponds to: GetTrainByIdQueryDto.cs
 */
export interface GetTrainByIdQueryDto {
  id: number;
  number: string;
  name: string;
}

/**
 * Command for POST /Trains and PUT /Trains/{id}
 * Corresponds to: CreateTrainCommand.cs / UpdateTrainCommand.cs
 */
export interface UpsertTrainCommand {
  number: string;
  name: string;
}
