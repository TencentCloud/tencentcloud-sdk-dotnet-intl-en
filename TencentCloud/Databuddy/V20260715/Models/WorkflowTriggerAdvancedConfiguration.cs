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

    public class WorkflowTriggerAdvancedConfiguration : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>&lt;p&gt;Retry mode for all tasks in the workflow. It is valid only when TriggerMode is CONTINUE_RUN.</p><p>Valid values:</p><ul><li>onFailure: automatically retries on failure</li><li>never: never retries</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskRetryMode")]
        public string TaskRetryMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskRetryMode", this.TaskRetryMode);
        }
    }
}

