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

    public class WorkflowTaskNodeBrief : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workflow ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkflowId")]
        public string WorkflowId{ get; set; }

        /// <summary>
        /// <p>Task ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>Task name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// <p>Task type name. For details, see the description of the TaskTypeName field in the TaskType data structure.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskTypeName")]
        public string TaskTypeName{ get; set; }

        /// <summary>
        /// <p>List of task dependencies.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DependOnList")]
        public DependOnBrief[] DependOnList{ get; set; }

        /// <summary>
        /// <p>Task resource group ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }

        /// <summary>
        /// <p>Task resource group name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupName")]
        public string ResourceGroupName{ get; set; }

        /// <summary>
        /// <p>X coordinate of the task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LeftCoordinate")]
        public float? LeftCoordinate{ get; set; }

        /// <summary>
        /// <p>Y coordinate of the task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopCoordinate")]
        public float? TopCoordinate{ get; set; }

        /// <summary>
        /// <p>Task retry policy.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskRetryStrategy")]
        public TaskRetryStrategy TaskRetryStrategy{ get; set; }

        /// <summary>
        /// <p>Task dependency run conditions.</p><p>ALL_SUCCESS: All upstream dependent tasks have been executed and succeeded.<br>ONE_SUCCESS: At least one upstream dependent task has succeeded.<br>NONE_FAILED: No dependent task has failed, and at least one dependent task is running.<br>ALL_DONE: All upstream dependent tasks have been executed and completed (regardless of success or failure).<br>ONE_FAILED: At least one upstream dependent task has failed.<br>ALL_FAILED: All upstream dependent tasks have failed.<br>ALL_DONE_AT_LEAST_ONE_SUCCESS: When all upstream dependent tasks reach a final state, dependency check is performed. If at least one task has succeeded, the dependency check succeeds; Otherwise, the task is skipped.<br>ALL_SKIPPED: When all upstream dependent tasks reach a final state, dependency check is performed. If all upstream states are success, failure, or upstream failure, the dependency check succeeds; Otherwise, the task is skipped.<br>ONE_DONE: When at least one upstream task is completed, dependency check is performed and succeeds; Otherwise, the task continues to wait for upstream tasks.<br>ALL_DONE_NONE_FAILED_AT_LEAST_ONE_SUCCESS: When all upstream dependent tasks reach a final state, dependency check is performed. If no upstream task has failed and at least one task has succeeded, the dependency check succeeds; Otherwise, the task is skipped.<br>NONE_SKIPPED: When all upstream dependent tasks reach a final state, dependency check is performed. If all upstream states are success, failure, or upstream failure, the dependency check succeeds; Otherwise, the task is skipped.<br>ALL_DONE_AT_LEAST_ONE_FAILED: When all upstream dependent tasks reach a final state, dependency check is performed. If at least one task has failed, the dependency check succeeds; Otherwise, the task is skipped.<br>ADVANCED: Configured when the run condition is in advanced mode.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DependOnRunCondition")]
        public string DependOnRunCondition{ get; set; }

        /// <summary>
        /// <p>Advanced dependency configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedDependencyConfig")]
        public AdvancedDependencyConfig AdvancedDependencyConfig{ get; set; }

        /// <summary>
        /// <p>Embedded workflow task node.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InnerTask")]
        public WorkflowTaskNodeBrief InnerTask{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkflowId", this.WorkflowId);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "TaskTypeName", this.TaskTypeName);
            this.SetParamArrayObj(map, prefix + "DependOnList.", this.DependOnList);
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
            this.SetParamSimple(map, prefix + "ResourceGroupName", this.ResourceGroupName);
            this.SetParamSimple(map, prefix + "LeftCoordinate", this.LeftCoordinate);
            this.SetParamSimple(map, prefix + "TopCoordinate", this.TopCoordinate);
            this.SetParamObj(map, prefix + "TaskRetryStrategy.", this.TaskRetryStrategy);
            this.SetParamSimple(map, prefix + "DependOnRunCondition", this.DependOnRunCondition);
            this.SetParamObj(map, prefix + "AdvancedDependencyConfig.", this.AdvancedDependencyConfig);
            this.SetParamObj(map, prefix + "InnerTask.", this.InnerTask);
        }
    }
}

