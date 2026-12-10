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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class RollbackProcessInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Is it possible to switch vip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsVipSwitchable")]
        public bool? IsVipSwitchable{ get; set; }

        /// <summary>
        /// vip exchangeable time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VipSwitchableTime")]
        public string VipSwitchableTime{ get; set; }

        /// <summary>
        /// Exchange instance list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExchangeInstanceInfoList")]
        public ExchangeInstanceInfo[] ExchangeInstanceInfoList{ get; set; }

        /// <summary>
        /// Exchange RO group list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExchangeRoGroupInfoList")]
        public ExchangeRoGroupInfo[] ExchangeRoGroupInfoList{ get; set; }

        /// <summary>
        /// Details of the current step
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentStep")]
        public string CurrentStep{ get; set; }

        /// <summary>
        /// Current step progress.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentStepProgress")]
        public long? CurrentStepProgress{ get; set; }

        /// <summary>
        /// Remaining time of the current step
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentStepRemainingTime")]
        public string CurrentStepRemainingTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IsVipSwitchable", this.IsVipSwitchable);
            this.SetParamSimple(map, prefix + "VipSwitchableTime", this.VipSwitchableTime);
            this.SetParamArrayObj(map, prefix + "ExchangeInstanceInfoList.", this.ExchangeInstanceInfoList);
            this.SetParamArrayObj(map, prefix + "ExchangeRoGroupInfoList.", this.ExchangeRoGroupInfoList);
            this.SetParamSimple(map, prefix + "CurrentStep", this.CurrentStep);
            this.SetParamSimple(map, prefix + "CurrentStepProgress", this.CurrentStepProgress);
            this.SetParamSimple(map, prefix + "CurrentStepRemainingTime", this.CurrentStepRemainingTime);
        }
    }
}

