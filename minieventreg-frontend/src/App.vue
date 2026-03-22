<template>
  <div id="app">
    <h1>Mini Event Registration</h1>
    <EventList />
  </div>
</template>

<script>
import EventList from './components/EventList.vue';

export default {
  name: 'App',
  components: {
    EventList
  }
}
</script>

<style>
body {
  font-family: Arial, sans-serif;
  background: #f8f8f8;
  margin: 0;
  padding: 0;
}
#app {
  max-width: 700px;
  margin: 40px auto;
  background: #fff;
  border-radius: 8px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.1);
  padding: 32px;
}
</style>
