import 'package:flutter/material.dart';
import 'package:rxdart/rxdart.dart';
import 'package:stock_hustler/common/widget/loading_stream_builder.dart';
import 'package:stock_hustler/ioc/ioc_container.dart';
import 'package:stock_hustler/router/service/router_provider.dart';
import 'package:stock_hustler/theme/service/theme_controller.dart';
import 'package:stock_hustler/theme/service/theme_provider.dart';

class AppRoot extends StatelessWidget {
  AppRoot({super.key});
  final _routerProvider = get<RouterProvider>();
  final _themeController = get<ThemeController>();
  final _themeProvider = get<ThemeProvider>();

  @override
  Widget build(BuildContext context) {
    return LoadingStreamBuilder(
      stream: Rx.combineLatest2(
        _themeController.themeColorStream,
        _themeController.themeModeStream,
        (color, mode) => (color, mode),
      ),
      builder: (context, themeColorWithMode) {
        final (themeColor, themeMode) = themeColorWithMode;

        return MaterialApp.router(
          debugShowCheckedModeBanner: false,
          title: 'Stock Hustler Jou',
          themeMode: themeMode,
          theme: _themeProvider.themeSeeded(seedColor: themeColor),
          darkTheme: _themeProvider.themeSeeded(seedColor: themeColor, brightness: Brightness.dark),
          routerConfig: _routerProvider.routerConfig,
        );
      },
    );
  }
}
