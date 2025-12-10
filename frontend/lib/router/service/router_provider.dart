import 'package:flutter/widgets.dart';
import 'package:go_router/go_router.dart';
import 'package:stock_hustler/router/extension/widget_extension.dart';
import 'package:stock_hustler/router/util/route_names.dart';
import 'package:stock_hustler/select_datasets/widget/select_datasets_page.dart';

class RouterProvider {
  final routerKey = GlobalKey<NavigatorState>();

  RouterConfig<Object> get routerConfig => _router;

  late final _router = GoRouter(
    navigatorKey: routerKey,
    initialLocation: '/${RouteNames.SELECT_DATASETS}',
    routes: [
      GoRoute(
        path: '/${RouteNames.SELECT_DATASETS}',
        name: RouteNames.SELECT_DATASETS,
        pageBuilder: (_, state) => SelectDatasetsPage().toFadeTransitionPage(state),
      ),
      // GoRoute(
      //   path: '/${RouteNames.COMPARISON_TABLE}',
      //   name: RouteNames.COMPARISON_TABLE,
      //   pageBuilder: (_, state) => DifferenceTablePage().toFadeTransitionPage(state),
      // ),
    ],
  );
}
