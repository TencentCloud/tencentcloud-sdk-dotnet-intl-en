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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class AutoCalloutTaskInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Number of called parties.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CalleeCount")]
        public ulong? CalleeCount{ get; set; }

        /// <summary>
        /// List of calling numbers.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Callers")]
        public string[] Callers{ get; set; }

        /// <summary>
        /// Start timestamp.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotBefore")]
        public long? NotBefore{ get; set; }

        /// <summary>
        /// End timestamp
        /// .
        /// Note: this field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotAfter")]
        public long? NotAfter{ get; set; }

        /// <summary>
        /// IvrId used by the task.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IvrId")]
        public ulong? IvrId{ get; set; }

        /// <summary>
        /// Task status:.
        /// 0 initial: task created, call not started.
        /// 1: running.
        /// 2 completed: all calls in the task are done.
        /// 3 ending: the task expires, but some calls are not ended.
        /// 4 stopped: the task expired and ended.
        /// 5 paused: recoverable to continue execution.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public ulong? State{ get; set; }

        /// <summary>
        /// <Task id>.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public ulong? TaskId{ get; set; }

        /// <summary>
        /// Maximum ringing duration. auto hang up when the duration threshold is reached. only own number supports this parameter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxRingTimeoutSecond")]
        public long? MaxRingTimeoutSecond{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "CalleeCount", this.CalleeCount);
            this.SetParamArraySimple(map, prefix + "Callers.", this.Callers);
            this.SetParamSimple(map, prefix + "NotBefore", this.NotBefore);
            this.SetParamSimple(map, prefix + "NotAfter", this.NotAfter);
            this.SetParamSimple(map, prefix + "IvrId", this.IvrId);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "MaxRingTimeoutSecond", this.MaxRingTimeoutSecond);
        }
    }
}

