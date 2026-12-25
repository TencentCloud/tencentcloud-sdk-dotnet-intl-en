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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class BruteAttackConfigRuleEDRInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Judgment duration, in minutes. Value: 1, 5, 10, 15, 20, 30, 60. The value must be unique for each option.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeRange")]
        public ulong? TimeRange{ get; set; }

        /// <summary>
        /// <p>Threshold, login failure (crack) count, above 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginFailTimes")]
        public ulong? LoginFailTimes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TimeRange", this.TimeRange);
            this.SetParamSimple(map, prefix + "LoginFailTimes", this.LoginFailTimes);
        }
    }
}

