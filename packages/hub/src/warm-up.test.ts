import { describe, expect, it } from 'vitest';
import { WARM_UP_SESSION_GAP_MS, warmedUpRecently } from './create.ts';

describe('warmedUpRecently', () => {
  const now = new Date('2026-11-25T20:00:00Z');
  it('is false when the player never answered', () => {
    expect(warmedUpRecently(undefined, now)).toBe(false);
  });
  it('is true after an answer a few minutes ago (an app restart, same session)', () => {
    expect(warmedUpRecently(new Date(now.getTime() - 5 * 60_000), now)).toBe(true);
  });
  it('is false after a long pause (a new play session)', () => {
    expect(warmedUpRecently(new Date(now.getTime() - WARM_UP_SESSION_GAP_MS - 1), now)).toBe(false);
  });
});
