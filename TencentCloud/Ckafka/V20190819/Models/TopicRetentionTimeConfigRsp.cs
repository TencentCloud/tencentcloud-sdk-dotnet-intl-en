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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class TopicRetentionTimeConfigRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Expected value, the message retention period (in minutes) set by user configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Expect")]
        public long? Expect{ get; set; }

        /// <summary>
        /// Current value, which is the current effective value (may contain dynamic adjustment in minutes).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Current")]
        public long? Current{ get; set; }

        /// <summary>
        /// Last modified time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModTimeStamp")]
        public long? ModTimeStamp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Expect", this.Expect);
            this.SetParamSimple(map, prefix + "Current", this.Current);
            this.SetParamSimple(map, prefix + "ModTimeStamp", this.ModTimeStamp);
        }
    }
}

