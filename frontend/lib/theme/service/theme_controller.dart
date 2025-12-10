import 'package:flutter/material.dart';
import 'package:rxdart/rxdart.dart';

class ThemeController {
  final _themeColorSubject = BehaviorSubject<Color>.seeded(Colors.blue);
  final _themeModeSubject = BehaviorSubject<ThemeMode>.seeded(ThemeMode.light);

  Stream<Color> get themeColorStream => _themeColorSubject.stream;
  Stream<ThemeMode> get themeModeStream => _themeModeSubject.stream;

  void switchThemeMode() {
    _themeModeSubject.add(_themeModeSubject.value == ThemeMode.dark ? ThemeMode.light : ThemeMode.dark);
  }

  void changeColor(Color color) => _themeColorSubject.add(color);
}
