import 'package:flutter/material.dart';
import 'package:stock_hustler/theme/extension/color_extension.dart';

class ThemeProvider {
  ThemeData themeSeeded({required Color seedColor, Brightness brightness = Brightness.light}) {
    final colorScheme = ColorScheme.fromSeed(
      seedColor: seedColor,
      brightness: brightness,
      dynamicSchemeVariant: DynamicSchemeVariant.content,
    );
    return ThemeData(
      colorScheme: colorScheme,
      appBarTheme: AppBarTheme(
        centerTitle: true,
        backgroundColor: colorScheme.primaryContainer,
        titleTextStyle:
            TextStyle(fontSize: 20, color: colorScheme.primaryContainer.getForegroundColorDependingOnBackground()),
        iconTheme: IconThemeData(color: colorScheme.primaryContainer.getForegroundColorDependingOnBackground()),
      ),
    );
  }
}
