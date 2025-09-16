
import { AbhaService } from '../../../../Infrastraucture/Services/abha-api.service';
import { SearchAbhaQuery } from '../search-abha-account.query';


export class SearchAbhaHandler {
  constructor(private readonly abhaService: AbhaService) {}

  async execute(query: SearchAbhaQuery): Promise<any> {
    return await this.abhaService.searchAbha(query.mobile);
  }
}
