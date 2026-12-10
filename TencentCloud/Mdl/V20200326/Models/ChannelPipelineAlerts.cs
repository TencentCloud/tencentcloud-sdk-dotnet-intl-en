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

namespace TencentCloud.Mdl.V20200326.Models
{
    using System.Collections.Generic;

    public class ChannelPipelineAlerts : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Alarm start time in UTC time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SetTime")]
        public string SetTime{ get; set; }

        /// <summary>
        /// Alarm end time in UTC time.
        /// This time is available only after the alarm ends.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClearTime")]
        public string ClearTime{ get; set; }

        /// <summary>
        /// Alarm type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Alarm details.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SetTime", this.SetTime);
            this.SetParamSimple(map, prefix + "ClearTime", this.ClearTime);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Message", this.Message);
        }
    }
}

