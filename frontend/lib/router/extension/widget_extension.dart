import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

const _FASTEST_ANIMATION_DURATION = Duration(milliseconds: 150);

extension AnimatedPageTransitionExtension on Widget {
  CustomTransitionPage<T> toFadeTransitionPage<T>(GoRouterState state) {
    return CustomTransitionPage<T>(
      key: state.pageKey,
      child: this,
      transitionDuration: _FASTEST_ANIMATION_DURATION,
      transitionsBuilder: (context, animation, _, child) {
        return FadeTransition(
          opacity: CurveTween(curve: Curves.easeInOut).animate(animation),
          child: child,
        );
      },
    );
  }
}
