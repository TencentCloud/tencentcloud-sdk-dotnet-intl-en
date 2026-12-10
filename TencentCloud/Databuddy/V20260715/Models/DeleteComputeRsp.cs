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

    public class DeleteComputeRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Whether there are running tasks (returned in the forced deletion scenario)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasRunningTasks")]
        public bool? HasRunningTasks{ get; set; }

        /// <summary>
        /// Whether the operation is successful
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public bool? Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HasRunningTasks", this.HasRunningTasks);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

