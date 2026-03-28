import { Component, OnInit } from '@angular/core';
import { Router, ActivatedRoute, NavigationEnd, Scroll } from '@angular/router';
import { IBreadCrumb } from '../../models/breadcrumb/breadcrumb';
@Component({
  selector: 'app-breadcrumb',
  templateUrl: './breadcrumb.component.html',
  styleUrls: ['./breadcrumb.component.scss']
})
export class BreadcrumbComponent implements OnInit {

  breadCrumbs: { label: string; url: string }[] = [];

  constructor(private router: Router, private activatedRoute: ActivatedRoute) { }

  ngOnInit(): void {
    this.breadCrumbs = this.createBreadcrumbs(this.activatedRoute.root);
    this.setupBreadcrumbsUpdate();
  }

  private setupBreadcrumbsUpdate(): void {
    this.router.events.subscribe((event) => {
      if (event instanceof Scroll && event.routerEvent instanceof NavigationEnd) {
        this.breadCrumbs = this.createBreadcrumbs(this.activatedRoute.root);
      }
    });
  }

  private createBreadcrumbs(route: ActivatedRoute, url: string = ''): IBreadCrumb[] {
    const breadcrumbs: IBreadCrumb[] = [];
    if (!route) {
      return breadcrumbs;
    }
    const segments = route.routeConfig?.path?.split('/');
    const nextUrl = this.getNextUrl(route.routeConfig, url);
    if (segments) {
      segments.forEach((segment, index) => {
        if (segment !== '') {
          url += `/${segment}`;
          this.processSegment(segment, index, url, route.snapshot.data, breadcrumbs, segments.length);
        }
      });
    }
    if (route.firstChild) {
      return [...breadcrumbs, ...this.createBreadcrumbs(route.firstChild, nextUrl)];
    }
    return breadcrumbs;
  }

  private getNextUrl(routeConfig: any, currentUrl: string): string {
    return routeConfig ? `${currentUrl}/${routeConfig.path}` : currentUrl;
  }

  private processSegment(
    segment: string,
    index: number,
    url: string,
    snapshotData: any,
    breadcrumbs: IBreadCrumb[],
    segmentsLength: number
  ): void {
    const label = snapshotData['breadcrumb'] || (index === segmentsLength - 1 ? segment : '');
    this.addBreadcrumb(label, url, snapshotData, index, segmentsLength, breadcrumbs);
  }

  private addBreadcrumb(
    label: any,
    url: string,
    snapshotData: any,
    index: number,
    segmentsLength: number,
    breadcrumbs: IBreadCrumb[]
  ): void {
    const skipBreadcrumb = snapshotData['breadcrumb']?.skip;
    const finalLabel = typeof label === 'object' ? label.label : label;

    if (!skipBreadcrumb || index !== segmentsLength - 1) {
      breadcrumbs.push({ label: finalLabel, url });
    }
  }

}
