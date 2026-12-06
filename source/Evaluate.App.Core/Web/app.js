"use strict";
(async () => {
  const input = document.querySelector("#expression"), status = document.querySelector("#status");
  const number = document.querySelector("#number"), normalised = document.querySelector("#normalised");
  const fault = document.querySelector("#fault");
  const stages = document.querySelector("#stages");
  const examples = document.querySelector("#examples");
  const leftToRight = document.querySelector("#left-to-right");
  const highlight = (text, start, length) => {
    const code = document.createElement("code"), mark = document.createElement("mark");
    mark.textContent = text.slice(start, start + length);
    code.append(text.slice(0, start), mark, text.slice(start + length));
    return code;
  };
  let revision = 0;
  try {
    const host = await window.evaluateHostReady;
    host.onmessage = ({ view, data }) => {
      if (view === "banner") document.querySelector("#banner").hidden = false;
      if (view === "expression") {
        input.disabled = false;
        examples.disabled = false;
        leftToRight.disabled = false;
        status.textContent = "Ready";
        input.focus();
      }
      if (view === "result" && data.revision === revision) {
        number.textContent = data.Number;
        status.textContent = data.Success ? "Pass" : "Fail";
        status.dataset.success = String(data.Success);
        fault.textContent = data.FaultReason || "";
        normalised.textContent = data.expression.replace(/\s+/g, "") || "Empty expression";
        stages.replaceChildren(...(data.Success ? data.Stages || [] : []).map(stage => {
          const item = document.createElement("li"), row = document.createElement("div"), arrow = document.createElement("span");
          arrow.textContent = "→";
          arrow.setAttribute("aria-label", "becomes");
          row.append(highlight(stage.BeforeExpression, stage.BeforeStart, stage.BeforeLength), arrow,
            highlight(stage.AfterExpression, stage.AfterStart, stage.AfterLength));
          item.append(row);
          return item;
        }));
        stages.hidden = stages.childElementCount === 0;
      }
    };
    input.addEventListener("input", () => {
      revision++;
      status.textContent = "Evaluating…";
      delete status.dataset.success;
      fault.textContent = "";
      number.textContent = "—";
      stages.replaceChildren();
      stages.hidden = true;
      host.send({ event: "expression", expression: input.value, applyLeftToRight: leftToRight.checked, revision });
    });
    examples.addEventListener("change", () => {
      input.value = examples.value;
      input.dispatchEvent(new Event("input", { bubbles: true }));
      examples.selectedIndex = 0;
      input.focus();
    });
    leftToRight.addEventListener("change", () => {
      document.querySelector("#parsing-order").textContent = leftToRight.checked
        ? "Evaluated left to right." : "Multiplication and division first.";
      input.dispatchEvent(new Event("input", { bubbles: true }));
    });
    host.send({ event: "ready" });
  } catch (error) {
    status.textContent = "Unable to start";
    normalised.textContent = error.message;
  }
})();
