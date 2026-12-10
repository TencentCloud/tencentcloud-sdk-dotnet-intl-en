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

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class WorkflowSchedulerConfigurationInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Specifies the time zone.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleTimeZone")]
        public string ScheduleTimeZone{ get; set; }

        /// <summary>
        /// Period type. Supported types:
        /// 
        /// ONEOFF_CYCLE: specifies a one-time cycle.
        /// YEAR_CYCLE: specifies the year cycle.
        /// MONTH_CYCLE: specifies the monthly cycle.
        /// WEEK_CYCLE: specifies the week cycle.
        /// DAY_CYCLE: specifies the day cycle.
        /// HOUR_CYCLE: specifies the hour cycle.
        /// MINUTE_CYCLE: specifies the minute cycle.
        /// CRONTAB_CYCLE: specifies the crontab expression type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CycleType")]
        public string CycleType{ get; set; }

        /// <summary>
        /// Self-Dependent. Valid values: parallel, serial, orderly. Default value: serial. 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelfDepend")]
        public string SelfDepend{ get; set; }

        /// <summary>
        /// Effective Start Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// Effective End Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// Cron expression
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrontabExpression")]
        public string CrontabExpression{ get; set; }

        /// <summary>
        /// Workflow dependency. Valid values: yes or no.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DependencyWorkflow")]
        public string DependencyWorkflow{ get; set; }

        /// <summary>
        /// 0: Do not modify
        /// 1: Reset the task's upstream dependency configuration to the default value
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyCycleValue")]
        public string ModifyCycleValue{ get; set; }

        /// <summary>
        /// The workflow contains cross-workflow dependencies and uses a cron expression for scheduling. If unified scheduling is saved, unsupported dependencies will be disconnected.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClearLink")]
        public bool? ClearLink{ get; set; }

        /// <summary>
        /// Takes effect when ModifyCycleValue = 1. Indicates the default modification of the upstream dependency time dimension. Valid values are:
        /// * CRONTAB
        /// * DAY
        /// * HOUR
        /// * LIST_DAY
        /// * LIST_HOUR
        /// * LIST_MINUTE
        /// * MINUTE
        /// * MONTH
        /// * RANGE_DAY
        /// * RANGE_HOUR
        /// * RANGE_MINUTE
        /// * WEEK
        /// * YEAR
        /// 
        /// https://capi.woa.com/object/detail?product=wedata&env=api_dev&version=2025-08-06&name=WorkflowSchedulerConfigurationInfo
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainCyclicConfig")]
        public string MainCyclicConfig{ get; set; }

        /// <summary>
        /// Takes effect when ModifyCycleValue = 1. Indicates the default modification of the upstream dependency - instance scope. Valid values are:
        /// * ALL_DAY_OF_YEAR
        /// * ALL_MONTH_OF_YEAR
        /// * CURRENT
        /// * CURRENT_DAY
        /// * CURRENT_HOUR
        /// * CURRENT_MINUTE
        /// * CURRENT_MONTH
        /// * CURRENT_WEEK
        /// * CURRENT_YEAR
        /// * PREVIOUS_BEGIN_OF_MONTH
        /// * PREVIOUS_DAY
        /// * PREVIOUS_DAY_LATER_OFFSET_HOUR
        /// * PREVIOUS_DAY_LATER_OFFSET_MINUTE
        /// * PREVIOUS_END_OF_MONTH
        /// * PREVIOUS_FRIDAY
        /// * PREVIOUS_HOUR
        /// * PREVIOUS_HOUR_CYCLE
        /// * PREVIOUS_HOUR_LATER_OFFSET_MINUTE
        /// * PREVIOUS_MINUTE_CYCLE
        /// * PREVIOUS_MONTH
        /// * PREVIOUS_WEEK
        /// * PREVIOUS_WEEKEND
        /// * RECENT_DATE
        /// 
        /// https://capi.woa.com/object/detail?product=wedata&env=api_dev&version=2025-08-06&name=WorkflowSchedulerConfigurationInfo
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubordinateCyclicConfig")]
        public string SubordinateCyclicConfig{ get; set; }

        /// <summary>
        /// Execution time left closed interval, for example: 00:00. only required when the CycleType is MINUTE_CYCLE.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutionStartTime")]
        public string ExecutionStartTime{ get; set; }

        /// <summary>
        /// Execution time right closed interval, for example: 23:59. only required when the CycleType is MINUTE_CYCLE.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutionEndTime")]
        public string ExecutionEndTime{ get; set; }

        /// <summary>
        /// Whether calendar scheduling is enabled. Valid values: 1 (enabled), 0 (disabled).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CalendarOpen")]
        public string CalendarOpen{ get; set; }

        /// <summary>
        /// Calendar id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CalendarId")]
        public string CalendarId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScheduleTimeZone", this.ScheduleTimeZone);
            this.SetParamSimple(map, prefix + "CycleType", this.CycleType);
            this.SetParamSimple(map, prefix + "SelfDepend", this.SelfDepend);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "CrontabExpression", this.CrontabExpression);
            this.SetParamSimple(map, prefix + "DependencyWorkflow", this.DependencyWorkflow);
            this.SetParamSimple(map, prefix + "ModifyCycleValue", this.ModifyCycleValue);
            this.SetParamSimple(map, prefix + "ClearLink", this.ClearLink);
            this.SetParamSimple(map, prefix + "MainCyclicConfig", this.MainCyclicConfig);
            this.SetParamSimple(map, prefix + "SubordinateCyclicConfig", this.SubordinateCyclicConfig);
            this.SetParamSimple(map, prefix + "ExecutionStartTime", this.ExecutionStartTime);
            this.SetParamSimple(map, prefix + "ExecutionEndTime", this.ExecutionEndTime);
            this.SetParamSimple(map, prefix + "CalendarOpen", this.CalendarOpen);
            this.SetParamSimple(map, prefix + "CalendarId", this.CalendarId);
        }
    }
}

