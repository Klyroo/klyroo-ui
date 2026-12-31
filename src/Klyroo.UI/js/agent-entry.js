// Opt-in agent & composable behaviors bundle (klyroo-agent.js).
// Loaded on demand via Klyroo.loadAgent() or direct dynamic import.
import { KlyrooBehaviors, definePrimitive, announce, createUndoStack } from './behaviors.js';
import { createAgent, observe, agentTools, registerWebMcp } from './agent.js';

const defaultAgent = createAgent();

const exportsObject = {
  behaviors: KlyrooBehaviors,
  definePrimitive,
  announce,
  createUndoStack,
  observe,
  agent: defaultAgent,
  createAgent,
  agentTools,
  registerWebMcp: (options) => registerWebMcp(defaultAgent, options),
};

globalThis.Klyroo = Object.assign(globalThis.Klyroo ?? {}, exportsObject);

export {
  KlyrooBehaviors,
  definePrimitive,
  announce,
  createUndoStack,
  createAgent,
  observe,
  agentTools,
  registerWebMcp,
  defaultAgent as agent,
};
