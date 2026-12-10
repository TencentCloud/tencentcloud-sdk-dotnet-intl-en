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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class TimeAutoScaleStrategy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Policy name, which is unique within one cluster.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyName")]
        public string StrategyName{ get; set; }

        /// <summary>
        /// Cooldown time after the policy is triggered, during which auto scaling cannot be triggered.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntervalTime")]
        public ulong? IntervalTime{ get; set; }

        /// <summary>
        /// Scaling action. Valid values: 1 (scale-out) and 2 (scale-in).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScaleAction")]
        public ulong? ScaleAction{ get; set; }

        /// <summary>
        /// Number of scaling operations.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScaleNum")]
        public ulong? ScaleNum{ get; set; }

        /// <summary>
        /// (Required) Rule status. Valid values: 1 (valid), 2 (invalid), and 3 (suspended).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyStatus")]
        public ulong? StrategyStatus{ get; set; }

        /// <summary>
        /// Rule priority. A smaller value indicates a higher priority.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public ulong? Priority{ get; set; }

        /// <summary>
        /// When multiple rules are triggered at the same time and some are not really executed, retries are performed within this time range.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryValidTime")]
        public ulong? RetryValidTime{ get; set; }

        /// <summary>
        /// Time scaling repetition policy.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RepeatStrategy")]
        public RepeatStrategy RepeatStrategy{ get; set; }

        /// <summary>
        /// Unique policy ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyId")]
        public ulong? StrategyId{ get; set; }

        /// <summary>
        /// Graceful scale-in switch.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GraceDownFlag")]
        public bool? GraceDownFlag{ get; set; }

        /// <summary>
        /// Graceful scale-in wait time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GraceDownTime")]
        public long? GraceDownTime{ get; set; }

        /// <summary>
        /// Whether to enable task protection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GraceDownProtectFlag")]
        public bool? GraceDownProtectFlag{ get; set; }

        /// <summary>
        /// Bound tag list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// Preset configuration group.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigGroupAssigned")]
        public string ConfigGroupAssigned{ get; set; }

        /// <summary>
        /// Calculation method for scaled‑out resources. Valid values: "DEFAULT", "INSTANCE", "CPU", and "MEMORYGB".
        /// "DEFAULT" indicates the default calculation method, which is identical to "INSTANCE".
        /// "INSTANCE" indicates the calculation method based on nodes. This is the default method.
        /// "CPU" indicates the calculation method based on the number of cores of the machine.
        /// "MEMORYGB" indicates the calculation method based on the memory size of the machine.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MeasureMethod")]
        public string MeasureMethod{ get; set; }

        /// <summary>
        /// Termination policy. "DEFAULT" indicates the default policy with which the scale-in is triggered by using scale-in rules. "TIMING" indicates scheduled termination.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TerminatePolicy")]
        public string TerminatePolicy{ get; set; }

        /// <summary>
        /// Maximum usage time. The minimum value is 1 hour, and the maximum value is 24 hours.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxUse")]
        public long? MaxUse{ get; set; }

        /// <summary>
        /// List of services deployed on the node. Valid values: HDFS and YARN. For details, see [Mapping Table for Component Names](https://www.tencentcloud.com/document/product/589/98760?from_cn_redirect=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SoftDeployInfo")]
        public long?[] SoftDeployInfo{ get; set; }

        /// <summary>
        /// Startup process list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceNodeInfo")]
        public long?[] ServiceNodeInfo{ get; set; }

        /// <summary>
        /// Compensatory scale-out. Valid values: 0 (disabled) and 1 (enabled).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompensateFlag")]
        public long? CompensateFlag{ get; set; }

        /// <summary>
        /// Scaling group ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public long? GroupId{ get; set; }

        /// <summary>
        /// Pod tag for the graceful scale-in business. Nodes are scaled in when the Pod mentioned above is not found on the node or the graceful scale-in time has elapsed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GraceDownLabel")]
        public TkeLabel[] GraceDownLabel{ get; set; }

        /// <summary>
        /// Task protection time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GraceDownProtectTime")]
        public long? GraceDownProtectTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StrategyName", this.StrategyName);
            this.SetParamSimple(map, prefix + "IntervalTime", this.IntervalTime);
            this.SetParamSimple(map, prefix + "ScaleAction", this.ScaleAction);
            this.SetParamSimple(map, prefix + "ScaleNum", this.ScaleNum);
            this.SetParamSimple(map, prefix + "StrategyStatus", this.StrategyStatus);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
            this.SetParamSimple(map, prefix + "RetryValidTime", this.RetryValidTime);
            this.SetParamObj(map, prefix + "RepeatStrategy.", this.RepeatStrategy);
            this.SetParamSimple(map, prefix + "StrategyId", this.StrategyId);
            this.SetParamSimple(map, prefix + "GraceDownFlag", this.GraceDownFlag);
            this.SetParamSimple(map, prefix + "GraceDownTime", this.GraceDownTime);
            this.SetParamSimple(map, prefix + "GraceDownProtectFlag", this.GraceDownProtectFlag);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "ConfigGroupAssigned", this.ConfigGroupAssigned);
            this.SetParamSimple(map, prefix + "MeasureMethod", this.MeasureMethod);
            this.SetParamSimple(map, prefix + "TerminatePolicy", this.TerminatePolicy);
            this.SetParamSimple(map, prefix + "MaxUse", this.MaxUse);
            this.SetParamArraySimple(map, prefix + "SoftDeployInfo.", this.SoftDeployInfo);
            this.SetParamArraySimple(map, prefix + "ServiceNodeInfo.", this.ServiceNodeInfo);
            this.SetParamSimple(map, prefix + "CompensateFlag", this.CompensateFlag);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamArrayObj(map, prefix + "GraceDownLabel.", this.GraceDownLabel);
            this.SetParamSimple(map, prefix + "GraceDownProtectTime", this.GraceDownProtectTime);
        }
    }
}

