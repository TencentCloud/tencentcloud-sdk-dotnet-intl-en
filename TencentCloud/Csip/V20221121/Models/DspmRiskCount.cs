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

    public class DspmRiskCount : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Number of pending risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnprocessedRisk")]
        public long? UnprocessedRisk{ get; set; }

        /// <summary>
        /// <p>Number of configuration risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigurationRisk")]
        [System.Obsolete]
        public long? ConfigurationRisk{ get; set; }

        /// <summary>
        /// <p>Baseline risk count</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BaselineDeviation")]
        [System.Obsolete]
        public long? BaselineDeviation{ get; set; }

        /// <summary>
        /// <p>Number of leakage risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LeakDetection")]
        [System.Obsolete]
        public long? LeakDetection{ get; set; }

        /// <summary>
        /// <p>Number of SQL abnormal behavior risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQLBehaviorAnomaly")]
        public long? SQLBehaviorAnomaly{ get; set; }

        /// <summary>
        /// <p>Number of permission exception risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermissionAnomaly")]
        public long? PermissionAnomaly{ get; set; }

        /// <summary>
        /// <p>Number of login behavior anomaly risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoginBehaviorAnomaly")]
        public long? LoginBehaviorAnomaly{ get; set; }

        /// <summary>
        /// <p>Number of attack surface risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackSurfaceRisk")]
        public long? AttackSurfaceRisk{ get; set; }

        /// <summary>
        /// <p>Count of sensitive operations on the account</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountSensitiveOperation")]
        public long? AccountSensitiveOperation{ get; set; }

        /// <summary>
        /// <p>Number of pending alarms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnprocessedAlarm")]
        public long? UnprocessedAlarm{ get; set; }

        /// <summary>
        /// <p>Add new event alarm</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NumOfNewAlarmEvent")]
        public long? NumOfNewAlarmEvent{ get; set; }

        /// <summary>
        /// <p>New configuration risk</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NumOfNewConfigRisk")]
        public long? NumOfNewConfigRisk{ get; set; }

        /// <summary>
        /// <p>Number of account risk entries</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountRisk")]
        public long? AccountRisk{ get; set; }

        /// <summary>
        /// <p>Number of configuration risk entries</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigRisk")]
        public long? ConfigRisk{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UnprocessedRisk", this.UnprocessedRisk);
            this.SetParamSimple(map, prefix + "ConfigurationRisk", this.ConfigurationRisk);
            this.SetParamSimple(map, prefix + "BaselineDeviation", this.BaselineDeviation);
            this.SetParamSimple(map, prefix + "LeakDetection", this.LeakDetection);
            this.SetParamSimple(map, prefix + "SQLBehaviorAnomaly", this.SQLBehaviorAnomaly);
            this.SetParamSimple(map, prefix + "PermissionAnomaly", this.PermissionAnomaly);
            this.SetParamSimple(map, prefix + "LoginBehaviorAnomaly", this.LoginBehaviorAnomaly);
            this.SetParamSimple(map, prefix + "AttackSurfaceRisk", this.AttackSurfaceRisk);
            this.SetParamSimple(map, prefix + "AccountSensitiveOperation", this.AccountSensitiveOperation);
            this.SetParamSimple(map, prefix + "UnprocessedAlarm", this.UnprocessedAlarm);
            this.SetParamSimple(map, prefix + "NumOfNewAlarmEvent", this.NumOfNewAlarmEvent);
            this.SetParamSimple(map, prefix + "NumOfNewConfigRisk", this.NumOfNewConfigRisk);
            this.SetParamSimple(map, prefix + "AccountRisk", this.AccountRisk);
            this.SetParamSimple(map, prefix + "ConfigRisk", this.ConfigRisk);
        }
    }
}

