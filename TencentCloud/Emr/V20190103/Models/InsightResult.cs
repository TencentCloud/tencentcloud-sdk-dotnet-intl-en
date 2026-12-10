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

    public class InsightResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// When Type is set to HIVE, the value is the Hive query ID; when Type is set to MAPREDUCE, SPARK or TEZ, the value is YarnAppID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// Insight application type. Valid values: HIVE, SPARK, MAPREDUCE, and TEZ.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Insight rule ID.
        /// HIVE-ScanManyMeta: excessively large amount of scanned metadata
        /// HIVE-ScanManyPartition: large table scan
        /// HIVE-SlowCompile: excessively long compilation durationHIVE-UnSuitableConfig: improper parameter
        /// MAPREDUCE-MapperDataSkew: Map data skew
        /// MAPREDUCE-MapperMemWaste: MapMemory resource waste
        /// MAPREDUCE-MapperSlowTask: Map slow task
        /// MAPREDUCE-MapperTaskGC:MapperTaskGC
        /// MAPREDUCE-MemExceeded: peak memory exceeded
        /// MAPREDUCE-ReducerDataSkew: Reduce data skew
        /// MAPREDUCE-ReducerMemWaste: ReduceMemory resource waste
        /// MAPREDUCE-ReducerSlowTask: Reduce slow task
        /// MAPREDUCE-ReducerTaskGC:ReducerTaskGC
        /// MAPREDUCE-SchedulingDelay: scheduling delay
        /// SPARK-CpuWaste: CPU resource waste
        /// SPARK-DataSkew: data skew
        /// SPARK-ExecutorGC:ExecutorGC
        /// SPARK-MemExceeded: peak memory exceeded
        /// SPARK-MemWaste: Memory resource waste
        /// SPARK-ScheduleOverhead:ScheduleOverhead
        /// SPARK-ScheduleSkew: scheduling skew
        /// SPARK-SlowTask: slow task
        /// TEZ-DataSkew: data skew
        /// TEZ-MapperDataSkew: Map data skew
        /// TEZ-ReducerDataSkew: Reduce data skew
        /// TEZ-TezMemWaste: Memory resource waste
        /// TEZ-TezSlowTask: slow task
        /// TEZ-TezTaskGC:TasksGC
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleID")]
        public string RuleID{ get; set; }

        /// <summary>
        /// Insight rule name. Refer to the description of RuleID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// Insight rule interpretation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleExplain")]
        public string RuleExplain{ get; set; }

        /// <summary>
        /// Details.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Detail")]
        public string Detail{ get; set; }

        /// <summary>
        /// Recommended message.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public string Suggestion{ get; set; }

        /// <summary>
        /// Insight anomaly metric value. For insight items of the same type, a larger value indicates higher severity. Insight items of different types are not comparable.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public long? Value{ get; set; }

        /// <summary>
        /// Scheduling task execution ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleTaskExecID")]
        public string ScheduleTaskExecID{ get; set; }

        /// <summary>
        /// Scheduling flow (DAG).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleFlowName")]
        public string ScheduleFlowName{ get; set; }

        /// <summary>
        /// Task node in the scheduling flow.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleTaskName")]
        public string ScheduleTaskName{ get; set; }

        /// <summary>
        /// Some core configurations of the YARN task.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobConf")]
        public string JobConf{ get; set; }

        /// <summary>
        /// Insight into structured information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Context")]
        public string Context{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "RuleID", this.RuleID);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "RuleExplain", this.RuleExplain);
            this.SetParamSimple(map, prefix + "Detail", this.Detail);
            this.SetParamSimple(map, prefix + "Suggestion", this.Suggestion);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "ScheduleTaskExecID", this.ScheduleTaskExecID);
            this.SetParamSimple(map, prefix + "ScheduleFlowName", this.ScheduleFlowName);
            this.SetParamSimple(map, prefix + "ScheduleTaskName", this.ScheduleTaskName);
            this.SetParamSimple(map, prefix + "JobConf", this.JobConf);
            this.SetParamSimple(map, prefix + "Context", this.Context);
        }
    }
}

