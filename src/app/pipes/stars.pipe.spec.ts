import { StarsPipe } from './stars.pipe';

describe('StarsPipe', () => {
  it('create an instance', () => {
    const pipe = new StarsPipe();
    expect(pipe).toBeTruthy();
  });
  it('shows 4 full stars for 4.6', () => {
  const pipe = new StarsPipe();
  expect(pipe.transform(4.6)).toBe('★★★★☆');
  });
  it('shows no full stars for 0', () => {
  const pipe = new StarsPipe();
  expect(pipe.transform(0)).toBe('☆☆☆☆☆');
  });
  it('shows 5 full stars for 5', () => {
  const pipe = new StarsPipe();
  expect(pipe.transform(5)).toBe('★★★★★');
  });
});
