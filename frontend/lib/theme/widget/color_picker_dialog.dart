import 'package:flutter/material.dart';
import 'package:flutter_colorpicker/flutter_colorpicker.dart';
import 'package:go_router/go_router.dart';

class ColorPickerDialog extends StatelessWidget {
  final Color color;
  final ValueChanged<Color> onColorChanged;
  ColorPickerDialog({super.key, required this.color, required this.onColorChanged});

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;
    return AlertDialog(
      contentPadding: EdgeInsets.zero,
      content: Stack(
        children: [
          Padding(
            padding: const EdgeInsets.symmetric(horizontal: 22.0, vertical: 32),
            child: SingleChildScrollView(
              child: Column(
                spacing: 10,
                children: [
                  Text(
                    'Choose theme color',
                    style: textTheme.titleLarge,
                  ),
                  BlockPicker(
                    pickerColor: color,
                    onColorChanged: onColorChanged,
                  ),
                ],
              ),
            ),
          ),
          Positioned(
            top: 5,
            right: 5,
            child: CloseButton(onPressed: () => context.pop()),
          ),
        ],
      ),
    );
  }
}
