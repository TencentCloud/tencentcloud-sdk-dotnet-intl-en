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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class CreateScheduleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Orchestration name, up to 128 characters. The name is unique for the same user.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleName")]
        public string ScheduleName{ get; set; }

        /// <summary>
        /// Orchestrate the bound trigger rule. The orchestration is triggered when an uploaded video hits the rule for the object.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Trigger")]
        public WorkflowTrigger Trigger{ get; set; }

        /// <summary>
        /// Orchestration task list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Activities")]
        public Activity[] Activities{ get; set; }

        /// <summary>
        /// Media Processing Service output storage location. If left blank, it inherits the storage location from Trigger.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputStorage")]
        public TaskOutputStorage OutputStorage{ get; set; }

        /// <summary>
        /// Storage directory for the output file. It should start and end with a slash (/), such as `/movie/201907/`.
        /// If left empty, it is the same as the directory of the trigger file.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputDir")]
        public string OutputDir{ get; set; }

        /// <summary>
        /// Event notification configuration of the task. If left blank, it indicates that no event notification will be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskNotifyConfig")]
        public TaskNotifyConfig TaskNotifyConfig{ get; set; }

        /// <summary>
        /// Resource ID. Ensure that the corresponding resource is enabled. The default value is the primary resource ID of the account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScheduleName", this.ScheduleName);
            this.SetParamObj(map, prefix + "Trigger.", this.Trigger);
            this.SetParamArrayObj(map, prefix + "Activities.", this.Activities);
            this.SetParamObj(map, prefix + "OutputStorage.", this.OutputStorage);
            this.SetParamSimple(map, prefix + "OutputDir", this.OutputDir);
            this.SetParamObj(map, prefix + "TaskNotifyConfig.", this.TaskNotifyConfig);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
        }
    }
}

