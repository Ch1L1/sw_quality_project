import 'package:flutter/material.dart';
import 'package:stock_hustler/app/app_root.dart';
import 'package:stock_hustler/ioc/ioc_container.dart';

void main() {
  WidgetsFlutterBinding.ensureInitialized();

  IocContainer.setup();

  runApp(AppRoot());
}
