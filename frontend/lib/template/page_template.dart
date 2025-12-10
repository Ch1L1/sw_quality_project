import 'package:flutter/material.dart';
import 'package:rxdart/rxdart.dart';
import 'package:stock_hustler/common/widget/loading_stream_builder.dart';
import 'package:stock_hustler/ioc/ioc_container.dart';
import 'package:stock_hustler/theme/service/theme_controller.dart';
import 'package:stock_hustler/theme/widget/color_picker_dialog.dart';

const PAGE_PADDING = EdgeInsets.only(left: 24, right: 24, bottom: 8, top: 8);

class PageTemplate extends StatelessWidget {
  final Widget child;
  final String? title;
  final Widget? bottomBarChild;
  PageTemplate({super.key, required this.child, this.title, this.bottomBarChild});

  final _themeController = get<ThemeController>();

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return LoadingStreamBuilder(
      stream: Rx.combineLatest2(
        _themeController.themeColorStream,
        _themeController.themeModeStream,
        (color, mode) => (color, mode),
      ),
      builder: (context, themeColorWithMode) {
        final (themeColor, themeMode) = themeColorWithMode;

        return Scaffold(
          bottomNavigationBar: _buildBottomBar(),
          backgroundColor: theme.colorScheme.surface,
          appBar: AppBar(
            title: title != null ? Text(title!) : null,
            actions: [_buildThemeColorPicker(context, themeColor), _buildThemeModeSwitcher(themeMode)],
          ),
          body: SafeArea(
            child: Padding(
              padding: PAGE_PADDING,
              child: child,
            ),
          ),
        );
      },
    );
  }

  Widget _buildThemeColorPicker(BuildContext context, Color themeColor) {
    return IconButton(
      onPressed: () {
        showDialog(
          context: context,
          builder: (_) => ColorPickerDialog(
            color: themeColor,
            onColorChanged: _themeController.changeColor,
          ),
        );
      },
      icon: Icon(Icons.palette_rounded),
    );
  }

  Widget _buildThemeModeSwitcher(ThemeMode themeMode) {
    return IconButton(
      onPressed: () => _themeController.switchThemeMode(),
      icon: Icon(themeMode == ThemeMode.dark ? Icons.light_mode_rounded : Icons.brightness_3_rounded),
    );
  }

  Widget _buildBottomBar() {
    return BottomAppBar(
      height: 55,
      child: Row(
        mainAxisAlignment: MainAxisAlignment.spaceBetween,
        children: [
          Text('© \$tock Hustler '),
          if (bottomBarChild != null) bottomBarChild!,
        ],
      ),
    );
  }
}
