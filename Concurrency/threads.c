#include <stdio.h>
#include <threads.h>

#define NTHREADS 10
thrd_t threads[NTHREADS];

int go(void *arg) {
  int n = *(int *)arg;
  printf("Hello from thread %d\n", n);
  return 100 + n;
  // REACHED?
}

int main() {
  int args[NTHREADS];
  for (int i = 0; i < NTHREADS; i++) {
    args[i] = i;
    thrd_create(&threads[i], go, &args[i]);
  }
  for (int i = 0; i < NTHREADS; i++) {
    int exitValue;
    thrd_join(threads[i], &exitValue);
    printf("Thread %d returned with %d\n", i, exitValue);
  }
  printf("Main thread done.\n");
}
