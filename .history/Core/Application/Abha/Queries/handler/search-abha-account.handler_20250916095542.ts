import { AbhaApiService } from "../../../../Infrastraucture/Services/abha-api.service";
import { SearchAbhaAccountQuery } from "../search-abha-account.query";



export class SearchAbhaAccountHandler {
  constructor(private apiService: AbhaApiService) {}

  async execute(query: SearchAbhaAccountQuery) {
    return this.apiService.searchAbha(query.mobile);
  }
}