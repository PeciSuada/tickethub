import { Component, inject, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { OrganizersApiService } from '../../../../api-services/organizers/organizers-api.service';
import {
  ListOrganizersRequest,
  ListOrganizersQueryDto,
} from '../../../../api-services/organizers/organizers-api.model';

/**
 * Admin overview of all organizers. Read only: an organizer edits only the own profile
 * (client area, /client/organizer-profile), so there is no create, edit or delete here.
 */
@Component({
  selector: 'app-organizers',
  standalone: false,
  templateUrl: './organizers.component.html',
  styleUrl: './organizers.component.scss',
})
export class OrganizersComponent
  extends BaseListPagedComponent<ListOrganizersQueryDto, ListOrganizersRequest>
  implements OnInit
{
  private api = inject(OrganizersApiService);
  private translate = inject(TranslateService);

  displayedColumns: string[] = ['name', 'user', 'contact', 'website'];

  constructor() {
    super();
    this.request = new ListOrganizersRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('ORGANIZERS.DIALOGS.ERROR_LOAD_LIST'));
        console.error('Load organizers error:', err);
      },
    });
  }

  onSearchChange(searchTerm: string): void {
    this.request.search = searchTerm;
    this.request.paging.page = 1;
    this.loadPagedData();
  }
}