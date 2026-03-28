import { ChangeDetectionStrategy, Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { AppConstants } from 'src/app/constants/app.constants';
import { AppMessages } from 'src/app/constants/app.messages';
import { PublicationTitleService } from 'src/app/services/backoffice/publicationtitle/publicationtitle.service';
import { PublicationTitles } from 'src/app/shared/models/publications/publicationTitles.model';

@Component({
  selector: 'app-publication-title-detail',
  templateUrl: './publication-title-detail.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class PublicationTitleDetailComponent {
  publicationTitle!: PublicationTitles;
  readonly appConstants: typeof AppConstants = AppConstants;
  readonly appMessage: typeof AppMessages = AppMessages;
  isOpen = false;

  constructor(private route: ActivatedRoute, private publicationService: PublicationTitleService, private toastrService: ToastrService) { }

  ngOnInit() {
    this.route.params.subscribe(params => {
      const publicationTitleId = params['id'];
      this.loadPublicationTitle(publicationTitleId);
    });
  }

  loadPublicationTitle(id: number) {
    this.publicationService.getPublicationById(id).subscribe(
      (response) => {
        this.publicationTitle = response;
      })
  }

  onCancel(origin: string) {
    if (origin === 'cancelBtn') {
      this.isOpen = false;
    }
  }

  addCategory() {
    const newCategory = document.getElementById('new-category') as HTMLInputElement;
    const newCategoryValue = newCategory.value;
    if (newCategoryValue.trim() !== '') {
      const publicationId = this.publicationTitle.title.id;
      this.publicationService.addLawArea(publicationId, newCategoryValue).subscribe(
        () => {
          this.toastrService.success(AppMessages.CATEGORY_ADDED_SUCCESS_MESSAGE);
          this.isOpen = false;
          newCategory.value = '';
        },
      )
    }
    this.isOpen = false;
  }

  openModal() {
    this.isOpen = true;
  }

  deleteLawArea(categoryId: number) {
    const publicationId = this.publicationTitle?.title?.id;
    if (!publicationId) {
      return;
    }
    this.publicationService.deleteLawArea(publicationId, categoryId).subscribe(
      () => {
        this.toastrService.success(AppMessages.CATEGORY_DELETED_SUCCESS_MESSAGE);
      }
    );
  }

}
