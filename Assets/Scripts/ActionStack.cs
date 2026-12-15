using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Actions
{
    public class ActionStack : MonoBehaviour
    {
        public interface IAction
        {
            void OnBegin(bool bFirstTime);
            void OnUpdate();
            void OnEnd();
            bool IsDone();
        }

        public abstract class Action : IAction
        {
            public virtual bool IsDone() { return true; }
            public virtual void OnBegin(bool bFirstTime) { }
            public virtual void OnEnd() { }
            public virtual void OnUpdate() { }

            public override string ToString()
            {
                return GetType().Name;
            }
        }

        public abstract class ActionBehavior : MonoBehaviour, IAction
        {
            public virtual bool IsDone() { return true; }
            public virtual void OnBegin(bool bFirstTime) { }
            public virtual void OnEnd() { }
            public virtual void OnUpdate() { }

            public override string ToString()
            {
                return GetType().Name;
            }
        }

        public abstract class ActionObject : ScriptableObject, IAction
        {
            public virtual bool IsDone() { return true; }
            public virtual void OnBegin(bool bFirstTime) { }
            public virtual void OnEnd() { }
            public virtual void OnUpdate() { }

            public override string ToString()
            {
                return GetType().Name;
            }
        }

        private List<IAction> actionStack = new List<IAction>();
        private HashSet<IAction> firstTimeActions = new HashSet<IAction>();
        private IAction currentAction;

        private static ActionStack main;

        #region Properties

        public List<IAction> Stack => actionStack;

        public IAction CurrentAction => currentAction;

        public bool IsEmpty => currentAction == null && actionStack.Count == 0;

        public static ActionStack Main
        {
            get
            {
                if (main == null && Application.isPlaying)
                {
                    GameObject go = new GameObject("MainActionStack");
                    DontDestroyOnLoad(go);
                    main = go.AddComponent<ActionStack>();
                }

                return main;
            }
        }

        #endregion

        public void PushAction(IAction action)
        {
            if (action != null)
            {
                // is the action already on the stack?
                actionStack.RemoveAll(a => a == action);

                // add to top of stack
                actionStack.Insert(0, action);

                // reset current action
                if (currentAction != null &&
                    currentAction != action)
                {
                    currentAction = null;
                }
            }
        }

        public T GetAction<T>() where T : class, IAction
        {
            foreach (IAction action in actionStack)
            {
                if (action is T result)
                {
                    return result;
                }
            }

            return null;
        }

        public bool Contains(IAction action)
        {
            return action != null && actionStack.Contains(action);
        }

        public void RemoveAction(IAction action)
        {
            if (Contains(action))
            {
                if (CurrentAction == action)
                {
                    action.OnEnd();
                    currentAction = null;
                }

                actionStack.Remove(action);
            }
        }

        protected virtual void Update()
        {
            UpdateActions();
        }

        protected virtual void UpdateActions()
        {
            // do we have actions?
            if (IsEmpty)
            {
                return;
            }

            // new action?
            while (currentAction == null &&
                   actionStack.Count > 0)
            {
                // set the current action
                currentAction = actionStack[0];

                // call OnBegin
                bool bFirstTime = !firstTimeActions.Contains(currentAction);
                firstTimeActions.Add(currentAction);
                currentAction.OnBegin(bFirstTime);

                // did OnBegin push or remove another action?
                if (currentAction != null)
                {
                    if (actionStack.Count > 0 &&
                        currentAction != actionStack[0])
                    {
                        currentAction = null;
                        UpdateActions();
                        return;
                    }
                }
            }

            // call OnUpdate
            if (currentAction != null)
            {
                // update it!
                currentAction.OnUpdate();

                // are we still the current action?
                if (actionStack.Count > 0 &&
                    currentAction == actionStack[0])
                {
                    // are we done?
                    if (currentAction.IsDone())
                    {
                        actionStack.RemoveAt(0);
                        currentAction.OnEnd();
                        firstTimeActions.Remove(currentAction);
                        currentAction = null;
                    }
                }
                else
                {
                    currentAction = null;
                }
            }
        }

        private void OnGUI()
        {
            if (this != main)
            {
                return;
            }

#if UNITY_EDITOR
            const float LINE_HEIGHT = 32.0f;

            GUI.color = new Color(0.0f, 0.0f, 0.0f, 0.7f);
            Rect r = new Rect(0, 0, 250.0f, LINE_HEIGHT * actionStack.Count);
            GUI.DrawTexture(r, Texture2D.whiteTexture);

            Rect line = new Rect(10, 0, r.width - 20, LINE_HEIGHT);
            for (int i = 0; i < actionStack.Count; i++)
            {
                GUI.color = actionStack[i] == currentAction ? Color.green : Color.white;
                GUI.Label(line, "#" + i + ": " + actionStack[i].ToString(), i == 0 ? UnityEditor.EditorStyles.boldLabel : UnityEditor.EditorStyles.label);
                line.y += line.height;
            }
#endif
        }
    }
}