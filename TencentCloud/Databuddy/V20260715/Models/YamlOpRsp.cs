/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class YamlOpRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Success.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Success")]
        public bool? Success{ get; set; }

        /// <summary>
        /// <p>Message.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// <p>Summary.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Summary")]
        public YamlSummary Summary{ get; set; }

        /// <summary>
        /// <p>Model.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public YamlDetail Model{ get; set; }

        /// <summary>
        /// <p>Dimension.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dimensions")]
        public YamlDetail[] Dimensions{ get; set; }

        /// <summary>
        /// <p>Metric.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metrics")]
        public YamlDetail[] Metrics{ get; set; }

        /// <summary>
        /// <p>List of model operation results (populated when the YAML uses the "models" array syntax; empty when the YAML uses the singular "model" syntax, in which case read "Model"). "model" and "models" are mutually exclusive within the same YAML; multiple "models" can carry "metrics" (associated via "model_ref") / "dimensions" (decoupled from the model).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Models")]
        public YamlDetail[] Models{ get; set; }

        /// <summary>
        /// <p>List of entity operation results (populated when the YAML uses the "entities" array syntax; empty when the YAML uses the singular "entity" syntax). "entity" and "entities" are mutually exclusive within the same YAML and will not appear at the same time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Entities")]
        public YamlDetail[] Entities{ get; set; }

        /// <summary>
        /// <p>Async task ID (returned when Async=true; 0 for synchronous operations).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>Task status: PENDING/RUNNING/SUCCESS/FAILED.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatus")]
        public string TaskStatus{ get; set; }

        /// <summary>
        /// <p>Error summary (non-empty only when the status is FAILED).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMessage")]
        public string ErrorMessage{ get; set; }

        /// <summary>
        /// <p>Details of objects skipped during Force cascading removal due to reasons such as lack of permissions (design §3.6). The overall status remains Success, but these objects are not removed and are listed here item by item (with readable reasons). This field is populated in both synchronous and equivalent asynchronous responses within budget.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkippedOfflineItems")]
        public SemanticSkippedOfflineItem[] SkippedOfflineItems{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Success", this.Success);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamObj(map, prefix + "Summary.", this.Summary);
            this.SetParamObj(map, prefix + "Model.", this.Model);
            this.SetParamArrayObj(map, prefix + "Dimensions.", this.Dimensions);
            this.SetParamArrayObj(map, prefix + "Metrics.", this.Metrics);
            this.SetParamArrayObj(map, prefix + "Models.", this.Models);
            this.SetParamArrayObj(map, prefix + "Entities.", this.Entities);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskStatus", this.TaskStatus);
            this.SetParamSimple(map, prefix + "ErrorMessage", this.ErrorMessage);
            this.SetParamArrayObj(map, prefix + "SkippedOfflineItems.", this.SkippedOfflineItems);
        }
    }
}

