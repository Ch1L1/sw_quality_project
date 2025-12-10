import 'package:get_it/get_it.dart';
import 'package:stock_hustler/difference/service/difference_service.dart';
import 'package:stock_hustler/router/service/router_provider.dart';
import 'package:stock_hustler/theme/service/theme_controller.dart';
import 'package:stock_hustler/select_datasets/service/dataset_service.dart';
import 'package:stock_hustler/theme/service/theme_provider.dart';

final get = GetIt.instance;

class IocContainer {
  IocContainer._();

  static void setup() {
    get.registerSingleton(RouterProvider());
    get.registerSingleton(ThemeController());
    get.registerSingleton(ThemeProvider());

    get.registerSingleton(DatasetService());
    get.registerSingleton(DifferenceService());
  }
}
