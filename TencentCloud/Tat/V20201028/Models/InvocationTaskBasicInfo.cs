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

namespace TencentCloud.Tat.V20201028.Models
{
    using System.Collections.Generic;

    public class InvocationTaskBasicInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Execution task ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvocationTaskId")]
        public string InvocationTaskId{ get; set; }

        /// <summary>
        /// Execution task status. valid values:.
        /// 
        /// - PENDING: waiting for distribution.
        /// - DELIVERING: distributing.
        /// - DELIVER_DELAYED: delivery delay.
        /// - DELIVER_FAILED: delivery fail.
        /// - START_FAILED: command start failed.
        /// - RUNNING: command RUNNING.
        /// - SUCCESS: command success.
        /// - FAILED: command execution failed, exit code not 0.
        /// - TIMEOUT: command timeout.
        /// - TASK_TIMEOUT: client no response.
        /// - CANCELLING: cancelling.
        /// - CANCELLED: canceled (command canceled before startup).
        /// - TERMINATED: suspended (canceled during command execution).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatus")]
        public string TaskStatus{ get; set; }

        /// <summary>
        /// Instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InvocationTaskId", this.InvocationTaskId);
            this.SetParamSimple(map, prefix + "TaskStatus", this.TaskStatus);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
        }
    }
}

